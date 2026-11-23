using System.Threading.Tasks;
using Astrophobia.Camera;
using Godot;
using Astrophobia.SystemBus;
using Astrophobia.Player;

public partial class Test : Area3D
{
    private static readonly StringName TestRig = "Test";
    [Export] private Label MainText;
    [Export] private Label Text;

    public override void _Ready()
    {
        base._Ready();
        BodyEntered += Start;
        MainText.LabelSettings.FontColor = new Color(1, 1, 1,0);
        Text.LabelSettings.FontColor = new Color(1, 1, 1,0);
    }

    public override void _ExitTree()
    {
        BodyEntered -= Start;
        base._ExitTree();
    }

    private async void Start(Node3D body)
    {
        if (body is not Player) return;
        Player _playr = (Player)body;
        var task  = _playr._cameraManager.ChangeCameraAsync(new ChangeCameraRequest(){
            CameraTarget = TestRig,
            BlendTime = 2.5f,
            TransitionType = Tween.TransitionType.Quad,
            EaseType = Tween.EaseType.Out
        });
        await Tesxt(task);
        _playr._cameraManager.ChangeCamera(new ChangeCameraRequest(){
            CameraTarget = "PlayerMainCamera",
            BlendTime = 2.5f,
            TransitionType = Tween.TransitionType.Quad,
            EaseType = Tween.EaseType.Out
        });
    }

    async Task Tesxt(Task<CameraChangeResult> In)
    {
        CameraChangeResult result = await In;
        if (result != CameraChangeResult.Arrived) return;
        Tween tween = CreateTween();
        tween.TweenProperty(MainText.LabelSettings, "font_color:a", 1.0f, 1.0)
            .From(0.0f);
        tween.TweenInterval(0.25);
        tween.TweenProperty(MainText, "position:y", 146.5f, 1.0)
            .From(186.5f);
        tween.SetParallel(true);
        tween.TweenProperty(Text.LabelSettings, "font_color:a", 1.0f, 1.0)
            .From(0.0f)
            .SetDelay(0.65);
        tween.SetParallel(false);
        tween.TweenInterval(2.0);
        tween.TweenProperty(MainText.LabelSettings, "font_color:a", 0.0f, 1.0)
            .From(1.0f);
        tween.SetParallel(true);
        tween.TweenProperty(Text.LabelSettings, "font_color:a", 0.0f, 1.0)
            .From(1.0f);
        tween.SetParallel(false);
        await ToSignal(tween, Tween.SignalName.Finished);
        return;
    }

    private void AfterCameraStops()
    {
        GD.Print("镜头停稳，执行后续逻辑");
    }
}
