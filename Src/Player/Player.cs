using Astrophobia.Core.FiniteStateMachine;
using Astrophobia.AnimHelper;
using Godot;

namespace Astrophobia.Player;
public partial class Player : CharacterBody3D
{
    StateMachine<Player> _fsm;
    [Export] private Node3D camrig;
    #region  Context
    
    [Export] public float MoveAccel = 50;
    [Export] public float MoveDecel = 50;
    [Export] public AnimationTree AnimTree;
    public Vector2 AnimTarge;
    public AnimationNodeStateMachinePlayback Anim;
    public Vector2 MoveInput;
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
    
    #endregion
    

    public override void _Ready()
    {
        base._Ready();
        Anim = (AnimationNodeStateMachinePlayback)AnimTree.Get("parameters/playback");
        AnimABBlender = AnimAbBlender.Create(AnimTree);
        _fsm = StateMachine<Player>.Create<Idle>(this);
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
        MoveInput = SystemBus.InputBus.MoveInput;
        _fsm.Update(delta);
        Rotation = new Vector3(0, camrig.Rotation.Y, 0);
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
        return (forward * MoveInput.Y + right * -MoveInput.X).Normalized();
    } 
}
