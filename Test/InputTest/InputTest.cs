using Godot;
using System;
using Astrophobia.SystemBus;

public partial class InputTest : Node
{
    [Export] Label MoveLabel;
    [Export] Label MouseScroll;
    [Export] Label MousMotion;
    public override void _Ready()
    {
        InputBus.ScrollWheel += (awa) => MouseScroll.Text = $"滚轮输入:{awa.ToString()}";
        InputBus.MouseMotion += (awa) => MousMotion.Text = $"鼠标输入:{awa.ToString()}";
    }
    public override void _Process(double delta)
    {
        MoveLabel.Text = $"移动输入:{InputBus.MoveInput.ToString()}";
    }
}
