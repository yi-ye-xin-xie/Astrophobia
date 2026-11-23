using Astrophobia.SystemBus;
using Godot;
namespace Astrophobia.InputManager;

public partial class InputManager : Node
{
    private Vector2 _MouseMotionThisFrame;
    public override void _Process(double delta)
    {
        InputBus.MoveInput = Input.GetVector("MoveLeft", "MoveRight", "MoveForward", "MoveBackward");
        InputBus.IsRunning = Input.IsActionPressed("Running");
        InputBus.RisaMouseMotion(_MouseMotionThisFrame);
        _MouseMotionThisFrame = Vector2.Zero;
    }
    public override void _UnhandledInput(InputEvent @event)
    {
        // 鼠标移动:更新位置并累计相对位移
        if (@event is InputEventMouseMotion motion)
        {
            InputBus.MousePos = motion.GlobalPosition;
            _MouseMotionThisFrame += (motion.Relative);
        }
    }
}
