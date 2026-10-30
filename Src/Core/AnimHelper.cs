using Godot;

namespace Astrophobia.AnimHelper
{
    public class AnimAbBlender
    {
        private const float AngleRate = 8f;
        private const float FlipTime = 0.5f;
        // 大幅转向交叉淡入的"缓动混合比"：
        //   0    = 完全线性（匀速转身）
        //   0.2  = 轻微缓动：起步/收尾各慢约 20%，中段峰值只比平均快约 10%
        //   1    = 完整 smoothstep（中段峰值 1.5 倍，太"抽"）
        private const float FlipEaseMix = 0.2f;
        private const float FlipDotThreshold = -0.38f;
        // BlendSpace2D 坐标的死区：纯正向输入时坐标会精确落在 blend point 上(Y=0)，
        // 此时 Y 的符号决定三角形插值归属，±0 之间翻转会导致动画抽搐。
        // 给一个远小于 blend point 间距(约 0.71)的偏置即可稳定归属。
        private const float BlendPointEpsilon = 0.01f;

        private string _animName;
        private readonly AnimationTree _animTree;
        private readonly AnimationNodeStateMachinePlayback _animPlayBack;

        private bool _flipTarget;
        private float _flipAmount;

        private string _posA;
        private string _posB;
        private string _blendAmount;

        float _currentAngle;
        Vector2 _lastDir = Vector2.Zero;

        private AnimAbBlender(AnimationTree animTree)
        {
            _animTree = animTree;
            _animPlayBack = _animTree.Get("parameters/playback").As<AnimationNodeStateMachinePlayback>();
        }

        public static AnimAbBlender Create(AnimationTree animAbBlender)
            => new AnimAbBlender(animAbBlender);

        public void Init(string animName, Vector2 inputVector, string posA = "PosA", string posB = "PosB", string blendAmount = "Blend")
        {
            _animName = animName;

            _posA = $"parameters/{_animName}/{posA}/blend_position";
            _posB = $"parameters/{_animName}/{posB}/blend_position";
            _blendAmount = $"parameters/{_animName}/{blendAmount}/blend_amount";

            _animPlayBack.Travel(_animName);
            _flipTarget = _flipAmount > 0.5f;

            // Move 子树此刻是否仍然可见？（当前节点是 Move，或正从 Move 淡出。）
            // 可见时【绝不能】把坐标直接对齐到新方向：那一帧的写入会立刻显示出来，
            // 就是 _currentAngle 在 0/π 之间一帧跳变的那些帧
            // —— 表现是人物"莫名其妙地猛地扭 180°"。
            // 只有子树完全不可见（从真正的静止起步）时才可以直接对齐，不会有可见影响。
            bool subtreeVisible =
                _animPlayBack.GetCurrentNode() == _animName ||
                _animPlayBack.GetFadingFromNode() == _animName;

            if (inputVector != Vector2.Zero)
            {
                Vector2 dir = inputVector.Normalized();
                // 注意：纯左右输入时 dir.y 可能是 ±0.0，Vector2.Angle() 会分别给出
                // +π / -π。这里无需纠正——下面写 BlendSpace 坐标时会用
                // BlendPointEpsilon 消掉这个边界效应。
                if (!subtreeVisible)
                {
                    // 完全不可见：直接对齐，瞬间写入不可见。
                    _currentAngle = dir.Angle();
                }
                else
                {
                    // 仍可见：延续正在显示的状态，从"当前占优空间"的坐标恢复角度。
                    int dom = _flipAmount > 0.5f ? 1 : 0;
                    _flipTarget = dom == 1;
                    Vector2 domPos = _animTree.Get(_flipTarget ? _posB : _posA).As<Vector2>();
                    float fromAngle = domPos.LengthSquared() > 0.0001f ? domPos.Angle() : dir.Angle();
                    _currentAngle = fromAngle;

                    // 大角度反向(>约112°)：把目标方向写进另一套（此刻权重≈0）空间并交叉淡入，
                    // 不再一帧把可见空间拧过 180°，观感是"急速转身"。
                    Vector2 fromDir = new(Mathf.Cos(fromAngle), Mathf.Sin(fromAngle));
                    if (fromDir.Dot(dir) < FlipDotThreshold)
                    {
                        _flipTarget = !_flipTarget;
                        _currentAngle = dir.Angle();
                        WriteAnimTarget();
                    }
                }
                _lastDir = dir;
            }
            else
            {
                // 无输入时保留字段现值，不重置，避免首帧角度突变。
                _lastDir = Vector2.Zero;
            }

            // 关键：立即写一次混合坐标。
            // Move.Enter 是在上一状态的 TrySwitch 里触发的，而 Update 要到下一帧才跑；
            // 若不在这里写，AnimationTree 会带着上一次移动留下的残留坐标多显示一帧
            // (可能是任意方向)，下一帧再瞬间跳到当前方向 —— 每次起步都抽一下。
            WriteAnimTarget();
        }

        // 大幅转向时写入 A/B Blend 节点的权重：线性 + 一点点缓动。
        // 纯线性(FlipEaseMix=0)是匀速转身；掺入 0.2 的 smoothstep 后，起步/收尾各慢约 20%、
        // 中段峰值只比平均快约 10%，既是"转身"而不是"急停急转"。
        private static float FlipWeight(float amount)
        {
            float smooth = amount * amount * (3f - 2f * amount);
            return amount + (smooth - amount) * FlipEaseMix;
        }

        public void Update(float deltaTime, Vector2 inputVector)
        {
            if (inputVector != Vector2.Zero)
            {
                Vector2 dir = inputVector.Normalized();
                if (_lastDir != Vector2.Zero && _lastDir.Dot(dir) < FlipDotThreshold)
                {
                    // 大角度反向：把目标切到"权重较低"的那套混合空间，再朝它交叉淡入。
                    // 不再瞬间赋值(_currentAngle = dir.Angle())——那一帧会把混合坐标
                    // 一帧挪过上百弧度，视觉上就是抽搐；现在由 FlipTime 秒的交叉淡入
                    // 完成转身，是转身速度的唯一旋钮。
                    // 注意不能无条件取反：上一次翻转还没淡完时(_flipAmount 在中间)，
                    // 取反会去写当前更可见的那套空间的坐标，把半可见的方向一帧挪走；
                    // 写权重低的那套则始终接近不可见，两次翻转之间也只是平滑折返。
                    _flipTarget = _flipAmount <= 0.5f;
                }

                _lastDir = dir;
            }

            _currentAngle = AnimHelper.GetAnimBlandPos(deltaTime, inputVector, _currentAngle, AngleRate);
            WriteAnimTarget();

            _flipAmount = Mathf.MoveToward(_flipAmount, (_flipTarget ? 1f : 0f), deltaTime / FlipTime);
            _animTree.Set(_blendAmount, FlipWeight(_flipAmount));
        }

        // 把当前角度写入"目标混合空间"的坐标。
        // 【勿做角度归一化】AnimationNodeBlendSpace2D 按 (cos,sin) 在圆周上找三角形插值，
        // 把 +π 归一成 -π 会让 Y 分量符号从 +0 翻到 -0，插值三角形在 ForwardLeft ↔
        // BackwardLeft 之间瞬跳 —— 表现为抽搐。
        // 【BlendPointEpsilon】纯正向输入时坐标恰好落在 blend point 正中心(Y=0)，
        // 此时三角形归属由 Y 的符号决定，±0 之间翻转同样会抽搐；给一个远小于
        // blend point 间距(≈0.71)的偏置即可稳定归属。
        private void WriteAnimTarget()
        {
            float cy = Mathf.Sin(_currentAngle);
            if (Mathf.Abs(cy) < BlendPointEpsilon)
                cy = BlendPointEpsilon;

            _animTree.Set(_flipTarget ? _posB : _posA, new Vector2(Mathf.Cos(_currentAngle), cy));
        }
    }

    public abstract class AnimHelper
    {
        public static float GetAnimBlandPos(double delta, Vector2 inputVector, float currentAngle, float angleRate)
        {
                if (inputVector == Vector2.Zero) return currentAngle;
                float angle = inputVector.Angle();
                float diff = Mathf.Wrap(angle - currentAngle, -Mathf.Pi, Mathf.Pi);
                return currentAngle + diff * (1f - Mathf.Exp(-angleRate * (float)delta));
        }
    }
}