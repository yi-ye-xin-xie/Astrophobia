using Godot;
using System.Collections.Generic;

namespace Astrophobia.Camera;

public partial class CameraHelper : Node
{
    private static Dictionary<StringName, CameraMount> CameraMounts = [];

    public static void Register(StringName id, CameraMount mount)
    {
        CameraMounts[id] = mount;
    }

    public static void Unregister(StringName id)
    {
        CameraMounts.Remove(id);
    }

    public static CameraMount GetMount(StringName id)
    {
        if (!CameraMounts.TryGetValue(id, out CameraMount mount)) return null;
        if (!IsInstanceValid(mount))
        {
            CameraMounts.Remove(id);
            return null;
        }

        return mount;
    }
}

public struct ChangeCameraRequest
{
    public StringName CameraTarget;
    public float? BlendTime;
    public Tween.TransitionType? TransitionType;
    public Tween.EaseType? EaseType;
}

public enum CameraChangeResult
{
    Arrived,       // 镜头已到达目标机位；瞬切也算
    Superseded,    // 混合过程中被新的切换请求替代
    InvalidTarget  // 目标机位无效
}
