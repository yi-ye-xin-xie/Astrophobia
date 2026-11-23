using System;
using Godot;

namespace Astrophobia.Interaction;

public partial class InteractionObject : Node3D,IInteractable
{
    public Action OnUpdate { get; set; }
    public InteractionText Name { get; set; }
    public InteractionText Description { get; set; }
    public InteractionText[] Data { get; set; }
    public InteractionAction[] ActionList { get; set; }
    [Export] public Vector3 BoundsCenter { get; set; }
    [Export] public Vector3 BoundsSize { get; set; }

    public virtual bool Interact(int interactionActionIndex)
    {
	    if(ActionList == null || interactionActionIndex >= ActionList.Length) return false;
	    InteractionAction currentAction = ActionList[interactionActionIndex];
	    if(currentAction.Handler is null) return false;
	    currentAction.Handler.Invoke();
	    return true;
    }
    
    public virtual void OnFocusEnter()
    {
         
    }

    public virtual void OnFocusExit()
    {
        
    }

	public Vector4 GetScreenRectSize(Camera3D camera) //获取物体的包围盒
	{
		Vector3 half = BoundsSize;
		Vector3 c = BoundsCenter;
		// 生成包围盒 8 个局部角点
		Vector3[] localCorners =
		[
			new Vector3(c.X - half.X, c.Y - half.Y, c.Z - half.Z),
			new Vector3(c.X + half.X, c.Y - half.Y, c.Z - half.Z),
			new Vector3(c.X - half.X, c.Y + half.Y, c.Z - half.Z),
			new Vector3(c.X + half.X, c.Y + half.Y, c.Z - half.Z),
			new Vector3(c.X - half.X, c.Y - half.Y, c.Z + half.Z),
			new Vector3(c.X + half.X, c.Y - half.Y, c.Z + half.Z),
			new Vector3(c.X - half.X, c.Y + half.Y, c.Z + half.Z),
			new Vector3(c.X + half.X, c.Y + half.Y, c.Z + half.Z),
		];
		Transform3D transform = GlobalTransform;
		bool anyValid = false;
		// 遍历角点,投影到屏幕并求最小外接矩形
		float minX = float.MaxValue, minY = float.MaxValue;
		float maxX = float.MinValue, maxY = float.MinValue;
		foreach (var localCorner in localCorners)
		{
			Vector3 worldCorner = transform * localCorner;
			// 跳过相机后面的点（简单处理，也可做近平面裁剪）
			if (camera.IsPositionBehind(worldCorner))
				continue;
			Vector2 screenPos = camera.UnprojectPosition(worldCorner);
			anyValid = true;
			if (screenPos.X < minX) minX = screenPos.X;
			if (screenPos.Y < minY) minY = screenPos.Y;
			if (screenPos.X > maxX) maxX = screenPos.X;
			if (screenPos.Y > maxY) maxY = screenPos.Y;
		}
		return anyValid ? new(minX, minY, maxX - minX, maxY - minY) : new Vector4(0, 0, 0, 0);
	}

}