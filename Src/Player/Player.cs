using Astrophobia.Core.FiniteStateMachine;
using Astrophobia.AnimHelper;
using Astrophobia.Camera;
using Godot;

namespace Astrophobia.Player;
public partial class Player : CharacterBody3D
{
    StateMachine<Player> _fsm;
    [Export] public CameraManager _cameraManager;

    private int _ownerPeerId;

    // 躯干跟随用的视角源。指向本玩家自己的 PlayerCamera 机位，
    // 而不是 CameraManager 当前的活动机位——驾驶无人机时躯干不该跟着转。
    private PlayerCamera Camera;

    // 躯干跟随视角的最大转向速度（度/秒）。<= 0 表示瞬时对齐。
    [Export] public float TorsoTurnSpeedDeg = 720f;

    #region  Context
    
    [Export] public float MoveAccel = 50;
    [Export] public float MoveDecel = 50;
    [Export] public AnimationTree AnimTree;
    public Vector2 AnimTarge;
    public AnimationNodeStateMachinePlayback Anim;
    public bool MoveFlipTarget;
    public float MoveFlipAmount;
    
    public AnimAbBlender AnimABBlender;

    //跳跃相关数值
    public float JumpSpeed; //跳跃速度(影响高度)    
    public int MaxJumpCount; //最大跳跃次数
    public int JumpCount; //当前跳跃次数
    
    //移动相关
    [Export] public float WalkSpeed = 5; //最大常态移动速度
    [Export] public float RunSpeedMult = 1.25f; //跑步速度乘数
    [Export] public float CrouchSpeedMult = 0.85f; //蹲下速度乘数
    [Export] public float LieSpeedMult = 0.5f; //趴下速度乘数
    
    public Vector2 MoveInput;
    public bool IsRunning;
    
    #endregion

    public void Initialize(int peerId)
    {
        _ownerPeerId = peerId;
    }

    public override void _EnterTree()
    {
        base._EnterTree();
        if (_ownerPeerId > 0)
            SetMultiplayerAuthority(_ownerPeerId, true);
    }

    public override void _Ready()
    {
        base._Ready();
        if (!IsMultiplayerAuthority()) return;
        ProcessPriority = 50;

        Anim = (AnimationNodeStateMachinePlayback)AnimTree.Get("parameters/playback");
        AnimABBlender = AnimAbBlender.Create(AnimTree);

        Camera ??= GetNodeOrNull<PlayerCamera>("CameraMount");
        _fsm = StateMachine<Player>.Create<Idle>(this);
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        if(!IsMultiplayerAuthority()) return;
        MoveInput = SystemBus.InputBus.MoveInput;
        IsRunning = SystemBus.InputBus.IsRunning;

        UpdateTorsoRotation((float)delta);

        _fsm.Update(delta);
    }

    /// <summary>
    /// 躯干只跟随水平朝向，不跟俯仰。
    /// 走最短路径，避免 359° → 1° 时绕一整圈。
    /// </summary>
    private void UpdateTorsoRotation(float dt)
    {
        if (Camera == null)
            return;

        float target = Camera.Yaw;
        float current = Rotation.Y;

        if (TorsoTurnSpeedDeg <= 0f)
        {
            Rotation = new Vector3(0f, target, 0f);
            return;
        }

        float diff = Mathf.Wrap(target - current, -Mathf.Pi, Mathf.Pi);
        float maxStep = Mathf.DegToRad(TorsoTurnSpeedDeg) * dt;
        float newYaw = current + Mathf.Clamp(diff, -maxStep, maxStep);

        Rotation = new Vector3(0f, newYaw, 0f);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if(!IsMultiplayerAuthority()) return;
        _fsm.PhysicsUpdate(delta);
        MoveAndSlide();
    }
    public Vector3 GetMoveDirection()
    {
        // 用视角朝向而不是躯干朝向：躯干是平滑跟随的，用它会拖慢移动方向。
        //
        // 符号说明：Input.GetVector(左, 右, 前, 后) 里"前"是负 Y，
        // 所以按 W 时 MoveInput = (0, -1)。要让它落在视角正前方，
        // forward 项必须乘 -MoveInput.Y；右同理乘 +MoveInput.X。
        float yaw = Camera != null ? Camera.Yaw : Rotation.Y;

        Vector3 forward = new Vector3(-Mathf.Sin(yaw), 0f, -Mathf.Cos(yaw));
        Vector3 right   = new Vector3( Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));

        return (forward * -MoveInput.Y + right * MoveInput.X).Normalized();
    } 
}
