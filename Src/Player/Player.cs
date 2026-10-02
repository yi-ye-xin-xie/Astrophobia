using Godot;
using System;
using Astrophobia.Core.FiniteStateMachine;

namespace Astrophobia.Player;
public partial class Player : Node
{
    public StateMachine<Player> Fsm;

    public override void _Ready()
    {
        base._Ready();
        Fsm = StateMachine<Player>.Create<Idle>(this);
    }
}
