using Astrophobia.Player;
using System;
using Godot;

public partial class Run : GroundedBase
{
    private const float IdleDelay = 0.08f;
    private float _noInputTime;

    public override void Enter(Type from)
    {
        base.Enter(from);
        _noInputTime = 0f;
        Context.AnimABBlender.Init("Run", Context.MoveInput);
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        _noInputTime = !Context.IsRunning || Context.MoveInput == Vector2.Zero ? _noInputTime + (float)delta : 0f;
        Context.AnimABBlender.Update((float)delta, Context.MoveInput);
    }

    public override void PhysicsUpdate(double delta)
    {
        base.PhysicsUpdate(delta);
        var target = Context.GetMoveDirection() * Context.WalkSpeed * Context.RunSpeedMult; // 目标速度 = 方向 x 最大速度
        Context.Velocity = Context.Velocity.MoveToward(target, Context.MoveAccel * (float)delta); // 朝目标速度加速
    }   

    override public void TrySwitch(double delta)
    {
        base.TrySwitch(delta);
        if (_noInputTime > IdleDelay && Context.MoveInput != Vector2.Zero)
        {
            Owner.Change<Move>();
        }
        else if(Context.MoveInput == Vector2.Zero)
        {
            Owner.Change<Idle>();
        }
    }
}
