using Godot;
using System;
using Astrophobia.Camera;

namespace Astrophobia.SystemBus
{
    public class InputBus
    {
        #region 输/入信号
        public static Vector2 MoveInput;
        public static Vector2 MousePos;
        public static bool IsRunning;
        public static event Action<Vector2> MouseMotion;

        public static void RisaMouseMotion(Vector2 move)
        {
            MouseMotion?.Invoke(move);
        }
        #endregion
    }

    public class SystemBus
    {
        public static event Action<StringName,ChangeCameraRequest> ChangeCamera;
        // (cameraId, rigId)：某个机位切过去、Blend 播完并且镜头停稳后触发。
        public static event Action<StringName,StringName> CameraBlendFinished;

        public static void RisaChangeCamera(StringName CamId,ChangeCameraRequest Request)
        {
            ChangeCamera?.Invoke(CamId, Request);
        }
        public static void RisaCameraBlendFinished(StringName CamId,StringName RigID)
        {
            CameraBlendFinished?.Invoke(CamId, RigID);
        }
    }
}
