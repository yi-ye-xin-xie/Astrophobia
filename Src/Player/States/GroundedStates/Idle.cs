using Godot;
using System;
using Astrophobia.Core.FiniteStateMachine;

namespace Astrophobia.Player;
public partial class Idle : GroundedBase
{
    public override void Enter(Type from)
    {
        base.Enter(from);
        Context.Anim.Travel("Idle01");
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        Context.Velocity = Context.Velocity.MoveToward(Vector3.Zero, Context.MoveDecel * (float)delta);
    }
    public override void TrySwitch(double delta)
    {
        base.TrySwitch(delta);
        if(Context.MoveInput != Vector2.Zero) Owner.Change<Move>();
    }

}