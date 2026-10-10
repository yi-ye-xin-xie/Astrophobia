using System;
using Godot;

namespace Astrophobia.Player;

public class Move : GroundedBase
{
    private const string PosA = "parameters/Move/Move/blend_position";
    private const string PosB = "parameters/Move/MoveFlip/blend_position";
    private const string BlendAmount = "parameters/Move/FlipBlend/blend_amount";
    const float FlipTime = 0.3f;
    private float FlipDotThreshold = -0.38f;
        
    private static float _currentAngle;
    private float _currentRadius = 1;
    private const float AngleRate = 8f;
    
    Vector2 _lastDir = Vector2.Zero;
    public override void Enter(Type from)
    {
        base.Enter(from);
        Context.Anim.Travel("Move");
        _currentAngle = Context.MoveInput.Angle(); 
        _lastDir = Context.MoveInput.Normalized();
    }

    public override void Update(double delta)
    {
        base.Update(delta);
        
        Vector2 dir = Context.MoveInput.Normalized();
        if (_lastDir != Vector2.Zero && _lastDir.Dot(dir) < FlipDotThreshold)
        {
            GD.Print("角度过大，使用交叉淡入");
            Context.MoveFlipTarget = !Context.MoveFlipTarget;
            _currentAngle = dir.Angle();
        }
        _lastDir = dir;
        Context.AnimTarge = GetAnimBlandPos(delta);
        Context.AnimTree.Set(Context.MoveFlipTarget ? PosB : PosA, Context.AnimTarge);
        Context.MoveFlipAmount = Mathf.MoveToward(Context.MoveFlipAmount, (Context.MoveFlipTarget ? 1:0), (float)delta / FlipTime);
        Context.AnimTree.Set(BlendAmount, Context.MoveFlipAmount);
    }

    public override void PhysicsUpdate(double delta)
    {
        base.PhysicsUpdate(delta);
        var target = Context.GetMoveDirection() * Context.Speed; // 目标速度 = 方向 x 最大速度
        Context.Velocity = Context.Velocity.MoveToward(target, Context.MoveAccel * (float)delta); // 朝目标速度加速
    }

    override public void TrySwitch(double delta)
    {
        base.TrySwitch(delta);
        if(Context.MoveInput == Vector2.Zero) Owner.Change<Idle>();
    }

    Vector2 GetAnimBlandPos(double delta)
    {
        float Angle = Context.MoveInput.Angle();
        float diff = Mathf.Wrap(Angle - _currentAngle, -Mathf.Pi, Mathf.Pi);
        _currentAngle += diff * (1f - Mathf.Exp(-AngleRate * (float)delta));
        _currentRadius += (1f - _currentRadius) * (1f - Mathf.Exp(-4f * (float)delta));
        var blend = new Vector2(
            Mathf.Cos(_currentAngle) * _currentRadius,
            Mathf.Sin(_currentAngle) * _currentRadius);
        return blend;
    }
}