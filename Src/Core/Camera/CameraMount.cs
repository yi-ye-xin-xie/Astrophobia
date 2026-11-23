using Godot;

namespace Astrophobia.Camera;

public partial class CameraMount : Node3D
{
    [Export] public float BlendTime = 0.25f;
    [Export] public Tween.TransitionType TransitionType;
    [Export] public Tween.EaseType EaseType;
    [Export] public StringName Id;
    [Export] public float Fov = 75f;
    [Export] public float Size = 10f;              // 正交投影用
    [Export] public float Near = 0.05f;
    [Export] public float Far = 4000f;
    [Export] public bool IsOrthogonal;
    [Export] public float SensitivityMult = 1f;
    [Export] public Environment Environment;
    [Export(PropertyHint.Layers3DRender)] public uint CullMask = 0xFFFFFFFF;

    public StringName MountId => Id.IsEmpty ? Name : Id;

    // manager 每帧读这两个
    public Transform3D ViewTransform => GlobalTransform;
    public float ViewFov => Fov;

    public override void _Ready()
    {
        base._Ready();
        CameraHelper.Register(MountId, this);
    }

    public override void _ExitTree()
    {
        CameraHelper.Unregister(MountId);
        base._ExitTree();
    }
}
