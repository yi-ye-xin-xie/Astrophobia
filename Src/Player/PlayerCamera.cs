using Godot;
using Astrophobia.Camera;
using Astrophobia.SystemBus;
using SysBus = Astrophobia.SystemBus.SystemBus;

namespace Astrophobia.Player;

/// <summary>
/// 第一人称机位。继承 <see cref="CameraMount"/>，只负责两件事：
/// 1. 用 One Euro 滤波跟随头部节点，滤掉动画抖动；
/// 2. 吃鼠标输入，维护 yaw / pitch。
/// 相机的实际渲染由 <see cref="CameraManager"/> 读取 <see cref="CameraMount.ViewTransform"/> 完成。
/// </summary>
public partial class PlayerCamera : CameraMount
{
    // ───────────────────────── 可调参数（检视面板） ─────────────────────────

    /// <summary>要跟随的头部节点（一般是 BoneAttachment3D）。留空则直接继承父级变换，不做位置滤波。</summary>
    [Export] private Node3D _target;

    /// <summary>鼠标灵敏度（弧度/像素）。</summary>
    [Export] public float Sensitivity = 0.01f;

    /// <summary>是否反转纵向视角。</summary>
    [Export] public bool InvertY;

    /// <summary>俯仰限位（度）。</summary>
    [Export] public float PitchLimitDeg = 85f;

    /// <summary>One Euro：静止时的最小截止频率 fc_min (Hz)。越小越稳、越滞后。</summary>
    [Export] public float MinCutoff = 1.0f;

    /// <summary>One Euro：速度增益 beta。越大越跟手，也越容易把抖动放进来。</summary>
    [Export] public float Beta = 0.02f;
    
    [Export] public float DerivativeCutoff = 1.0f;
    
    [Export] public float MaxOffset = 0.05f;
    
    private Player _player;
    
    public bool IsActive { get; set; } = true;

    /// <summary>当前视角的水平朝向（弧度）。躯干跟随、移动方向都读它。</summary>
    public float Yaw => _yaw;

    /// <summary>当前视角的垂直朝向（弧度）。</summary>
    public float Pitch => _pitch;

    private float _yaw;                 // 水平朝向（累积鼠标 X）
    private float _pitch;               // 垂直俯仰（累积鼠标 Y）
    private Vector2 _mouseDelta;        // 本帧累计的鼠标相对位移（原始像素）

    // ───────────────────── One Euro 滤波的内部状态 ─────────────────────

    // 滤波器是"有记忆"的系统：必须逐帧、按顺序喂入同一条信号。
    private bool _filterInit;               // 是否已收到第一个样本（首帧直接对齐，避免从原点飞过来）
    private Vector3 _xPrev = Vector3.Zero;  // 上一帧的【滤波后】位置 y[n-1]
    private Vector3 _dxPrev = Vector3.Zero; // 上一帧的【平滑后】速度估计

    // ───────────────────────── 生命周期 ─────────────────────────

    public override void _Ready()
    {
        if(!IsMultiplayerAuthority()) return;
        base._Ready();                          // 注册到 CameraManager

        // 有目标才做位置滤波，此时必须脱离父级，自己写世界坐标；
        // 没目标就老老实实继承父级，靠场景里摆的位置。
        TopLevel = _target != null;
        if (_target != null)
            GlobalPosition = _target.GlobalPosition;

        // 命名方法订阅，才能在 _ExitTree 里退订（lambda 无法退订）。
        InputBus.MouseMotion += OnMouseMotion;
        _player = GetParent() as Player;
        _player._cameraManager.ChangeCamera(new ChangeCameraRequest(){CameraTarget = "PlayerMainCamera"});
    }

    public override void _ExitTree()
    {
        InputBus.MouseMotion -= OnMouseMotion;
        base._ExitTree();                       // 从 CameraManager 注销
    }

    // ───────────────────────── 每帧 ─────────────────────────

    // 事件回调：只做"累计"，不做运算。一个渲染帧内可能收到多次鼠标事件，
    // 累加后再统一处理，比在回调里直接算更稳。
    private void OnMouseMotion(Vector2 motion) => _mouseDelta += motion;

    public override void _Process(double delta)
    {
        if(!IsMultiplayerAuthority()) return;
        if (!IsActive)
        {
            _mouseDelta = Vector2.Zero;         // 非活动时丢弃输入，避免切回来时突然甩一下
            return;
        }

        float dt = (float)delta;

        // ── 1) 位置：对"头部基准点"做 One Euro 低通，滤掉动画抖动 ──
        if (_target != null)
        {
            Vector3 raw = _target.GlobalPosition;
            Vector3 filtered = Filter(raw, dt);

            // ── 2) 限幅：滤波会让相机滞后于目标，这里的滞后距离封顶，
            //        超过就把多余分量拉回边界（防止相机被甩出头部）。──
            if (MaxOffset > 0f)
            {
                Vector3 offset = filtered - raw;
                if (offset.LengthSquared() > MaxOffset * MaxOffset)
                    filtered = raw + offset.Normalized() * MaxOffset;
            }

            GlobalPosition = filtered;
        }

        // ── 3) 朝向：只吃鼠标，不叠加父级旋转 ──
        float sens = Sensitivity * SensitivityMult;
        float dy = InvertY ? _mouseDelta.Y : -_mouseDelta.Y;

        _yaw   -= _mouseDelta.X * sens;
        _pitch  = Mathf.Clamp(_pitch + dy * sens,
                              -Mathf.DegToRad(PitchLimitDeg),
                               Mathf.DegToRad(PitchLimitDeg));

        // 关键：用完必须清零，否则鼠标只要动过就会一直转下去。
        _mouseDelta = Vector2.Zero;

        Rotation = new Vector3(_pitch, _yaw, 0f);
    }

    // ───────────────────────── One Euro 滤波 ─────────────────────────

    /// <summary>
    /// One Euro 滤波器（Vector3 版）。
    /// 核心：用信号的"速度"动态调节低通截止频率——
    ///   慢 → 截止频率低 → 强平滑（去抖）
    ///   快 → 截止频率高 → 弱平滑（跟手、低延迟）
    /// </summary>
    /// <param name="value">本帧原始位置（世界坐标）。</param>
    /// <param name="dt">距上一帧的秒数。</param>
    private Vector3 Filter(Vector3 value, float dt)
    {
        // (0) dt 非法（暂停/单步/时间异常）时不做任何事，顺便避免除零。
        if (dt <= 0f)
            return value;

        // (1) 首帧：没有历史就算不出速度，直接以输入作为"上一帧输出"初始化状态。
        if (!_filterInit)
        {
            _filterInit = true;
            _xPrev = value;          // 对齐当前输入
            _dxPrev = Vector3.Zero;  // 初始速度视为 0
            return value;
        }

        // (2) 原始速度 = 位置差分 / dt。
        //     用【上一帧的滤波输出】xPrev 做差（论文做法）：比用原始输入更平滑、抗噪。
        Vector3 derivative = (value - _xPrev) / dt;

        // (3) 对速度再做一次低通。
        //     速度是从含噪位置差分出来的，噪声被 /dt 放大；若不压一压，
        //     带噪速度去调 fc，会把噪声"调制"回位置，去抖效果打折。
        float dAlpha = Alpha(DerivativeCutoff, dt);
        Vector3 ederivative = _dxPrev.Lerp(derivative, dAlpha);

        // (4) 自适应截止频率：静止 |edx|≈0 → fc = MinCutoff（强平滑）；
        //     运动越快 → fc 越大（弱平滑、低延迟）。
        float cutoff = MinCutoff + Beta * ederivative.Length();

        // (5) 用上面的 fc 对位置做低通，得到本帧输出。
        float alpha = Alpha(cutoff, dt);
        Vector3 filtered = _xPrev.Lerp(value, alpha);

        // (6) 更新记忆：本帧输出成为下一帧的"上一帧"。顺序不能反。
        _xPrev = filtered;
        _dxPrev = ederivative;

        return filtered;
    }

    /// <summary>
    /// 一阶低通的插值系数。
    /// 由连续一阶低通 tau*(dy/dt) + y = x 离散化得 alpha = dt/(dt+tau)；
    /// 又因为截止频率与时间常数满足 tau = 1/(2*pi*fc)，所以 alpha = 1/(1 + tau/dt)。
    /// 关键在于它依赖 dt，因此滤波强度【与帧率无关】。
    /// </summary>
    private static float Alpha(float cutoff, float dt)
    {
        float tau = 1f / (Mathf.Tau * cutoff); // Mathf.Tau = 2π
        return 1f / (1f + tau / dt);           // = dt/(dt+tau)
    }

    /// <summary>传送/重生时调用：清空历史，让下一次 Filter 重新对齐（否则会平滑飞过来）。</summary>
    public void ResetFilter() => _filterInit = false;
}
