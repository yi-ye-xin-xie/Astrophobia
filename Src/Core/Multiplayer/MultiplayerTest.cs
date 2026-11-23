using Godot;
using System;

public partial class MultiplayerTest : Node
{
    [Export] public Button Join;
    [Export] public Button Host;
    [Export] public Button Leave;

    private MultiplayerManager _multiplayerManager;

    public override void _Ready()
    {
        base._Ready();
        _multiplayerManager =
            GetNode<MultiplayerManager>("/root/MultiplayerManager");
        Join.Pressed += JoinOnPressed;
        Host.Pressed += HostOnPressed;
    }

    private void HostOnPressed()
    {
        _multiplayerManager.Host();
    }

    private void JoinOnPressed()
    {
        _multiplayerManager.Client();
    }
}
