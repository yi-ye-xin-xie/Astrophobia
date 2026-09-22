using Astrophobia.SystemBus;
using Godot;
namespace Astrophobia.InputManager;

public partial class InputManager : Node
{
    private Vector2 _MouseMotionThisFrame;
    private Vector2 _ScrollWheelThisFrame;
    public override void _Process(double delta)
    {
        InputBus.MoveInput = Input.GetVector("MoveForward", "MoveBackward", "MoveLeft", "MoveRight");
        InputBus.MouseMotion.Invoke(_MouseMotionThisFrame);
        InputBus.ScrollWheel.Invoke(_ScrollWheelThisFrame);
        _MouseMotionThisFrame = Vector2.Zero;
        _ScrollWheelThisFrame = Vector2.Zero;
    }
    public override void _UnhandledInput(InputEvent @event)
    {
        // 鼠标移动:更新位置并累计相对位移
        if (@event is InputEventMouseMotion motion)
        {
            InputBus.MousePos = motion.GlobalPosition;
            _MouseMotionThisFrame += (motion.Relative);
        }
        // 鼠标滚轮按钮:按方向转换为纵向(+X/+/-X)的滚动量
        if (@event is InputEventMouseButton button)
        {
            _ScrollWheelThisFrame = (button.ButtonIndex switch
            {
                MouseButton.WheelUp => new Vector2(0, button.Factor),
                MouseButton.WheelDown => new Vector2(0, -button.Factor),
                MouseButton.WheelLeft => new Vector2(-button.Factor, 0),
                MouseButton.WheelRight => new Vector2(button.Factor, 0),
                _ => Vector2.Zero
            });
        }
    }
}
