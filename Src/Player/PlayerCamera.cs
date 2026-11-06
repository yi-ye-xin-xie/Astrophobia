using Godot;
using System;
using Astrophobia.Camera;
using Astrophobia.GameData;
using Astrophobia.SystemBus;

public partial class PlayerCamera : Node3D
{
    public override void _Ready()
    {
        base._Ready();
        SystemBus.RisaChangeCamera("CameraMain","PlayerMainCamera");
    }
}
