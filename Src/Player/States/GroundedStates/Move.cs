using System;
using Godot;

namespace Astrophobia.Player;

public class Move : GroundedBase
{
    // 换键防抖：A/D 同时按住，或快速换键时，MoveInput 会瞬间变成 (0,0)。
    // 若立刻切 Idle，紧接着松手又切回 Move，动画树会先做 0.3s 的 Move->Idle01 淡出；
    // 而重新进入时 Init() 的对齐写入正好落在这段淡出还没结束的时候（Move 仍有约 90% 权重），
    // 表现为人物"莫名其妙地一帧扭 180°"，并且之后还要站着滑行 0.3s 才恢复走路
    // （当时逐帧日志显示：每次离开 Move 都在 0.3s 后才回来）。
    // 因此短暂的空输入先留在 Move 里（这段期间只减速），超过这个时间才真的切 Idle。
    private const float IdleDelay = 0.08f;
    private float _noInputTime;

    public override void Enter(Type from)
    {
        base.Enter(from);
        _noInputTime = 0f;
        Context.AnimABBlender.Init("Move", Context.MoveInput);
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        _noInputTime = Context.MoveInput == Vector2.Zero ? _noInputTime + (float)delta : 0f;
        Context.AnimABBlender.Update((float)delta, Context.MoveInput);
    }

    public override void PhysicsUpdate(double delta)
    {
        base.PhysicsUpdate(delta);
        var target = Context.GetMoveDirection() * Context.WalkSpeed; // 目标速度 = 方向 x 最大速度
        Context.Velocity = Context.Velocity.MoveToward(target, Context.MoveAccel * (float)delta); // 朝目标速度加速
    }   

    override public void TrySwitch(double delta)
    {
        base.TrySwitch(delta);
        // 短暂的空输入(换键间隙)不切 Idle；超过防抖时间才切，保证松开后能快速停下
        if (_noInputTime > IdleDelay) Owner.Change<Idle>();
        if (Context.IsRunning)
        {
            Owner.Change<Run>();
        }
    }
}
