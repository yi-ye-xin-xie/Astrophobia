using Godot;
using System;

namespace Astrophobia.Interaction;
public interface IInteractable
{
	//TODO 编写交互系统
	// TODO 编写交互基类

    Action OnUpdate { get; }
    InteractionText Name { get; }
    InteractionText Description { get; }
    InteractionAction[] ActionList { get; }
    Vector3 BoundsCenter { get; }
    Vector3 BoundsSize { get; }

    bool Interact(int interactionActionIndex);
    void OnFocusEnter();
    void OnFocusExit();

    Vector4 GetScreenRectSize(Camera3D camera);
}
