using Godot;
using System;
namespace Astrophobia.SystemBus;

public partial class InputBus
{
    #region 输/入信号
    public static Vector2 MoveInput;
    public static Vector2 MousePos;
    public static event Action<Vector2> MouseMotion;
    public static event Action<Vector2> ScrollWheel;

    public static void RisaMouseMotion(Vector2 move)
    {
        MouseMotion?.Invoke(move);
    }
    public static void RisaScrollWheel(Vector2 move)
    {
        ScrollWheel?.Invoke(move);
    }
    #endregion
}
