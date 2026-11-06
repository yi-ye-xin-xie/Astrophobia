using Godot;
using Godot.Collections;

namespace Astrophobia.Camera;

public partial class CameraManager : Node
{
    [Export] private StringName _cameraName;
    private static Dictionary<StringName, CameraRig> Rigs = [];

    public static void Register(StringName id, CameraRig rig) { Rigs[id] = rig; }
    public static void Unregister(StringName id) { Rigs.Remove(id); }

    public static CameraRig GetRig(StringName id)
    {
        if (!Rigs.TryGetValue(id, out CameraRig rig)) return null;
        if (!IsInstanceValid(rig)) { Rigs.Remove(id); return null; }
        return rig;
    }

    private Camera3D _camera;
    private CameraRig _currentCamera;
    private Tween _tween;
    private bool _blending;

    public override void _Ready()
    {
        base._Ready();
        ProcessPriority = 100;

        _camera = new Camera3D { Current = true };
        AddChild(_camera);
        SystemBus.SystemBus.ChangeCamera += OnChangeCamera;
    }

    private void OnChangeCamera(StringName CamID, StringName RigID)
    {
        if(CamID == _cameraName) ChangeCamera(RigID);
    }

    public void ChangeCamera(StringName rigID)
    {
        CameraRig rig = GetRig(rigID);
        if (rig == null || rig == _currentCamera) return;

        _tween?.Kill();
        _currentCamera = rig;

        // 离散参数：不能插值，立刻切
        _camera.Projection = rig.IsOrthogonal
            ? Camera3D.ProjectionType.Orthogonal
            : Camera3D.ProjectionType.Perspective;
        _camera.Near = rig.Near;
        _camera.Far = rig.Far;
        _camera.CullMask = rig.CullMask;
        _camera.Environment = rig.Environment;

        float duration = rig.BlendTime;

        if (duration <= 0f)
        {
            _blending = false;
            SnapTo(rig);
            return;
        }

        Transform3D from = _camera.GlobalTransform;
        float fromFov  = _camera.Fov;
        float fromSize = _camera.Size;

        _blending = true;

        _tween = CreateTween();
        _tween.TweenMethod(
            Callable.From<float>(w =>
            {
                Transform3D target = rig.ViewTransform;
                _camera.GlobalTransform = from.InterpolateWith(target, w);
                _camera.Fov  = Mathf.Lerp(fromFov,  rig.Fov,  w);
                _camera.Size = Mathf.Lerp(fromSize, rig.Size, w);
            }),
            0f, 1f, duration);

        _tween.Finished += () =>
        {
            _blending = false;
            SnapTo(rig);
        };
    }

    public override void _Process(double delta)
    {
        if (_blending) return;
        if (!IsInstanceValid(_currentCamera)) return;

        SnapTo(_currentCamera);
    }

    private void SnapTo(CameraRig rig)
    {
        _camera.GlobalTransform = rig.ViewTransform;
        _camera.Fov  = rig.Fov;
        _camera.Size = rig.Size;
    }
}