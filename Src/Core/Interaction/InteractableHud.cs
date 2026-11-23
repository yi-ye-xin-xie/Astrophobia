using Godot;
using System;
using System.Diagnostics;
using Astrophobia.Camera;

namespace Astrophobia.Interaction;
public partial class InteractableHud : Control
{
    [Export] private NinePatchRect _rect;
    [Export] private BoxContainer _interactionData;
    [Export] private BoxContainer _actionList;

    [Export] private Control _cursor;

    [Export(PropertyHint.Range, "0.0,1.2,0.01")]
    private float _rowHeightRatio = 0.0f;

    private IInteractable _currentInteractable;

    private InteractionText[] _descriptions;
    private float[] _cursorPos;
    
    private Tween _rectTween;
    private Tween _cursorTween;
    

    private Vector2 _viewportSize;
    public override void _Ready()
    {
        _rect.Modulate = new Color(1, 1, 1, 0f);
        _rect.Scale = new Vector2(1.5f, 1.5f);
    }

    public override void _Process(double delta)
    {
        if(_currentInteractable == null) return;
        UpdateRect(_currentInteractable.GetScreenRectSize(CameraManager.CurrentCamera));
    }

    private void UpdateRect(Vector4 rect)
    {
        _viewportSize = GetViewport().GetVisibleRect().Size;
        Vector2 size = new Vector2(rect.Z, rect.W).Clamp(Vector2.Zero, _viewportSize);
        Vector2 pos = new Vector2(rect.X, rect.Y).Clamp(Vector2.Zero, _viewportSize - size);
        _rect.Position = pos;
        _rect.Size = size;
    }
    
    public void OnNewFocus(IInteractable interactable)
    {
        _rectTween?.Kill();
        _rectTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        
        _rectTween.TweenProperty(_rect, "modulate:a", 1, 0.25f);
        _rectTween.Parallel().TweenProperty(_rect, "scale", new Vector2(1, 1), 0.25f);
        
        ClearChildren(_interactionData);
        ClearChildren(_actionList);
        _currentInteractable = interactable;
        
        CreatLabel(interactable.Name, _interactionData, true);
        CreatLabel(interactable.Description, _interactionData, true);
        
        int i = 0;
        float lastPos = 0;
        _cursorPos = new float[interactable.ActionList?.Length ?? 0];
            foreach (var interactionText in interactable.ActionList)
            {
                float pos;
                Label label = CreatLabel(interactionText.Name, _actionList, false);
                if (i == 0)
                {
                    pos = (label.GetCombinedMinimumSize().Y - _cursor.Size.Y) / 2;
                    _cursorPos[0] = pos;
                    lastPos = pos;
                }
                else
                {
                    pos = (lastPos + label.GetCombinedMinimumSize().Y) + 1;
                    _cursorPos[i] = pos;
                    lastPos = pos;
                }

                i++;
            }; 
        Visible = true;
    }
    public void OnLostFocus()
    {
        _rectTween.Kill();
        _rectTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _rectTween.TweenProperty(_rect, "modulate:a", 0, 0.25f);
        _rectTween.Parallel().TweenProperty(_rect, "scale", new Vector2(1.5f, 1.5f), 0.25f);
        _rectTween.Finished += () =>
        {
            Visible = false;
            _currentInteractable = null;
        };
    }

    public void CurrentActionChanged(int idx)
    {
        _cursorTween?.Kill();
        _cursorTween = CreateTween().SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.Out);
        _cursorTween.TweenProperty(_cursor, "position:y", _cursorPos[idx], 0.15f);
    }
    
    Label CreatLabel(InteractionText text,Node pos,bool right)
    {
        Label label = InteractionHelper.CreatLabel(text, new Vector2(100,20));
        label.HorizontalAlignment = right ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        label.VerticalAlignment = VerticalAlignment.Center;
        label.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        pos.AddChild(label);
        return label;
    }

    void ClearChildren(Node node)
    {
        foreach (var child in node.GetChildren())
        {
            node.RemoveChild(child);
            child.QueueFree();
        }
    }
}
