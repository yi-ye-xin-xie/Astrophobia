using Godot;
using System;
using Astrophobia.Core.FiniteStateMachine;

namespace Astrophobia.Player;
public partial class Idle : GroundedBase
{
    public override void Enter(Type from)
    {
        base.Enter(from);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update(double delta)
    {
        base.Update(delta);
    }

    public override void TrySwitch(double delta)
    {
        base.TrySwitch(delta);
    }

    public override void PhysicsUpdate(double delta)
    {
        base.PhysicsUpdate(delta);
    }
}
