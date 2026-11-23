using System;
using Godot;

namespace Astrophobia.Interaction;

public partial class InteractionTestObject : InteractionObject
{
	public override void _Ready()
	{
		base._Ready();

		Name = new InteractionText("HUD 测试物体",InteractionText.Size.Large);
		Description = new InteractionText("用于测试 HUD 的名称、描述与屏幕边框。");
		BoundsCenter = new Vector3(0f, 1.45f, 0f);
		BoundsSize = new Vector3(0.45f, 0.6f, 0.16f);
		OnUpdate = static () => { };
		ActionList =
		[
			new InteractionAction
			{
				Name = new InteractionText("测试动作一"),
				Priority = 0,
				Visible = true,
				Handler = () => GD.Print("测试动作一")
			},
			new InteractionAction
			{
				Name = new InteractionText("测试动作二", InteractionText.Size.Large),
				Priority = 1,
				Visible = true,
				Handler = () => GD.Print("测试动作二")
			}
		];
	}
}
