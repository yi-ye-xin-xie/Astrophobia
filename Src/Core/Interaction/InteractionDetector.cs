using Astrophobia.Camera;
using Astrophobia.SystemBus;
using Godot;
using Godot.Collections;

namespace Astrophobia.Interaction;
public partial class InteractionDetector : Node
{
    [Export] private InteractableHud _currentHud;
    private IInteractable _currentObject;
    private Camera3D _camera;
    
    private int _currentAction = 0;
    private int _MaxAction = 0;

    public override void _PhysicsProcess(double delta)
    {
        _camera ??= CameraManager.CurrentCamera;
        if (_camera is null)
        {
            UpdateFocus(null);
            return;
        }

        Node? hit = GetRayHitNode();
        IInteractable? next = hit is null ? null : FindInteractable(hit);
        UpdateFocus(next);
    }

    private void UpdateFocus(IInteractable? next)
    {
        if (ReferenceEquals(next, _currentObject))
            return;

        if (_currentObject is not null)
        {
            _currentObject.OnFocusExit();
            _currentHud.OnLostFocus();
        }

        _currentObject = next;

        if (_currentObject is not null)
        {
            _currentAction = 0;
            _MaxAction = _currentObject.ActionList.Length;
            _currentObject.OnFocusEnter();
            _currentHud.OnNewFocus(_currentObject);
            _currentHud.CurrentActionChanged(_currentAction);
        }
    }

    private Node? GetRayHitNode()
    {
        Vector3 from = _camera.GetPosition();
        Vector3 to = from - _camera.GlobalBasis.Z * 5.0f;
        PhysicsRayQueryParameters3D query = PhysicsRayQueryParameters3D.Create(from, to);
        Dictionary result = _camera.GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (result.Count > 0)
        {
            return result["collider"].As<Node>();
        }
        return null;
    }

    private static IInteractable? FindInteractable(Node? node) //查找可交互对
    {
        while (node != null) //向上查找父节点，直到找到实现IInteractable接口的节点
        {
            if (node is IInteractable interactable) //如果节点实现了IInteractable接口，则返回该节点
                return interactable;
            node = node.GetParent(); //继续向上查找父节点
        }
        return null;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if(_currentObject is null) return;
        if (@event.IsActionPressed("Interact")) _currentObject.Interact(_currentAction);
        if (@event.IsActionPressed("InteractionActionNext")) Step(+1);
        else if (@event.IsActionPressed("InteractionActionPrevious")) Step(-1);
    }
    private void Step(int dir)
    {
        int count = _currentObject.ActionList?.Length ?? 0;
        if (count == 0) return;

        // 循环选择：到头回到另一端
        _currentAction = (_currentAction + dir + count) % count;

        _currentHud?.CurrentActionChanged(_currentAction);
    }
}
