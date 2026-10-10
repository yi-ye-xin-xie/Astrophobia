using Godot;
using Astrophobia.Core.FiniteStateMachine;

namespace Astrophobia.Player;
public partial class Player : CharacterBody3D
{
    StateMachine<Player> _fsm;

    #region  Context
    
    [Export] public float MoveAccel = 50;
    [Export] public float MoveDecel = 50;
    [Export] public float Speed = 5;
    [Export] public AnimationTree AnimTree;
    public Vector2 AnimTarge;
    public AnimationNodeStateMachinePlayback Anim;
    public Vector2 MoveInput;
    public bool MoveFlipTarget;
    public float MoveFlipAmount;
    
    #endregion
    

    public override void _Ready()
    {
        base._Ready();
        Anim = (AnimationNodeStateMachinePlayback)AnimTree.Get("parameters/playback");
        _fsm = StateMachine<Player>.Create<Idle>(this);
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        MoveInput = SystemBus.InputBus.MoveInput;
        _fsm.Update(delta);
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        _fsm.PhysicsUpdate(delta);
        MoveAndSlide();
    }
    public Vector3 GetMoveDirection()
    {
        Vector3 forward = -Transform.Basis.Z;
        Vector3 right = Transform.Basis.X;
        return (forward * MoveInput.Y + right * MoveInput.X).Normalized();
    } 
}
