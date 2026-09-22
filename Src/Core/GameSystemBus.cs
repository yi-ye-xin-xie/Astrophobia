using Godot;
using System;
namespace Astrophobia.SystemBus;

public partial class InputBus
{
    #region 输/入信号
    public static Vector2 MoveInput;
    public static Vector2 MousePos;
    public static Action<Vector2> MouseMotion;
    public static Action<Vector2> ScrollWheel;
    #endregion
}
