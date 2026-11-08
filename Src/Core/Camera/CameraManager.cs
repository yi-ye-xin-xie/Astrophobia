using System.Threading.Tasks;
using Godot;


namespace Astrophobia.Camera;

public partial class CameraManager : Node
{
    [Export] private StringName _cameraName;

    private Camera3D _camera;
    private CameraRig _currentCamera;
    private Tween _tween;
    private bool _blending;

    private TaskCompletionSource<CameraChangeResult> _pendingCompletion;

    public override void _Ready()
    {
        base._Ready();
        ProcessPriority = 100;

        _camera = new Camera3D { Current = true };
        _camera.TopLevel = true;
        AddChild(_camera);
    }
    
    public void ChangeCamera(ChangeCameraRequest request){ _ = ChangeCameraAsync(request); }
    
    public Task<CameraChangeResult> ChangeCameraAsync(ChangeCameraRequest request)
    {
        CameraRig TargetRig = CameraHelper.GetRig(request.CameraTarget);
        if (!GodotObject.IsInstanceValid(TargetRig)) return Task.FromResult(CameraChangeResult.InvalidTarget);
        if(TargetRig == _currentCamera)
        {
            if(_blending && _pendingCompletion != null) return _pendingCompletion.Task;
            return Task.FromResult(CameraChangeResult.Arrived);
        }
        float BlendTime = request.BlendTime.HasValue ? request.BlendTime.Value : TargetRig.BlendTime;
        Tween.EaseType Ease = request.EaseType.HasValue ? request.EaseType.Value : TargetRig.EaseType;
        Tween.TransitionType transition = request.TransitionType.HasValue ? request.TransitionType.Value : TargetRig.TransitionType;
        
        //初始化tween与此前的Task
        _pendingCompletion?.TrySetResult(CameraChangeResult.Superseded);
        _pendingCompletion = null;
        _tween?.Kill();
        
        _currentCamera = TargetRig;
        
        if (BlendTime <= 0f)
        {
            SnapTo(TargetRig);
            _blending = false;
            return  Task.FromResult(CameraChangeResult.Arrived);
        }
        var completion = new TaskCompletionSource<CameraChangeResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingCompletion = completion;
        _blending = true;
        
        Transform3D startTransform = _camera.GlobalTransform;
        Transform3D targetTransform;
        float startFov = _camera.Fov;
        float targetFov = TargetRig.Fov;
        float startSize = _camera.Size;
        float targetSize = TargetRig.Size;
        
        _tween = CreateTween().SetEase(Ease).SetTrans(transition);

        _tween.TweenMethod(
            Callable.From<float>(weight =>
            {
                targetTransform = TargetRig.ViewTransform;
                _camera.GlobalTransform = startTransform.InterpolateWith(targetTransform,weight);
                _camera.Fov = Mathf.Lerp(startFov, targetFov, weight);
                _camera.Size = Mathf.Lerp(startSize, targetSize, weight);
            }), 0f, 1f, BlendTime);
        _tween.Finished += () =>
        {
            if (_pendingCompletion != completion)
                return;
            _camera.GlobalTransform = TargetRig.ViewTransform;
            _camera.Fov = targetFov;
            _camera.Size = targetSize;
            _blending = false;
            if (_pendingCompletion == completion) _pendingCompletion = null; 
            completion.TrySetResult(CameraChangeResult.Arrived);
        };
        return completion.Task;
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