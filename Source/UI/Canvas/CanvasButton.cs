using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DebugMod.UI.Canvas;

public class CanvasButton : CanvasImage
{
    internal static CanvasBorder hoverBorder;

    internal static void BuildHoverBorder()
    {
        hoverBorder?.Destroy();
        hoverBorder = new CanvasBorder("HoverBorder")
        {
            Size = new Vector2(1, 1),
            Color = UICommon.accentColor,
            ActiveSelf = false
        };
        hoverBorder.OnUpdate += () =>
        {
            if (hoverBorder.Parent == null || !hoverBorder.Parent.ActiveInHierarchy)
            {
                hoverBorder.ActiveSelf = false;
            }
        };
        hoverBorder.Build();
    }

    private CanvasText text;
    private bool toggled;
    private bool useHoverBorder = true;

    public CanvasText Text => text;

    public bool Toggled
    {
        get => toggled;
        set
        {
            if (toggled == value) return;
            toggled = value;
            UpdateToggled();
        }
    }

    public event Action OnClicked;
    protected override bool Interactable => true;

    public CanvasButton(string name) : base(name)
    {
        SetImage(UICommon.panelBG);
        AddBorder();

        text = new CanvasText("ButtonText")
        {
            Parent = this,
            Alignment = TextAnchor.MiddleCenter
        };
    }

    public CanvasTextField SetTextField()
    {
        CanvasTextField textField = new("ButtonTextField")
        {
            Parent = this,
            Alignment = TextAnchor.MiddleCenter
        };
        text = textField;
        return textField;
    }

    public void RemoveText() => text = null;
    public void RemoveHoverBorder() => useHoverBorder = false;

    public void ImageOnly(Texture2D tex, Rect subSprite = default)
    {
        SetImage(tex, subSprite);
        RemoveText();
        RemoveBorder();
        RemoveHoverBorder();
    }

    protected override IEnumerable<CanvasNode> ChildList()
    {
        foreach (CanvasNode child in base.ChildList()) yield return child;
        if (hoverBorder?.Parent == this) yield return hoverBorder;
        if (text != null) yield return text;
    }

    protected override void OnUpdateSize()
    {
        if (text != null) text.Size = Size;
        base.OnUpdateSize();
    }

    public override void Build()
    {
        base.Build();
        AddEventTrigger(EventTriggerType.PointerDown, _ => OnClicked?.Invoke());

        if (!useHoverBorder) return;

        AddEventTrigger(EventTriggerType.PointerEnter, _ =>
        {
            if (hoverBorder == null) return;

            hoverBorder.Parent = this;
            hoverBorder.Size = Size;
            hoverBorder.ActiveSelf = IsMouseOver();

            GameObject sibling = Border != null ? Border.GameObject : GameObject;
            hoverBorder.GameObject.transform.SetSiblingIndex(sibling.transform.GetSiblingIndex() + 1);
            OnUpdate += UpdateHoverBorder;
        });
        AddEventTrigger(EventTriggerType.PointerExit, _ =>
        {
            if (hoverBorder?.Parent == this) hoverBorder.ActiveSelf = false;
            OnUpdate -= UpdateHoverBorder;
        });
    }

    private void UpdateToggled()
    {
        SetImage(toggled ? UICommon.panelStrongBG : UICommon.panelBG);
    }

    private void UpdateHoverBorder()
    {
        if (hoverBorder?.Parent == this) hoverBorder.ActiveSelf = IsMouseOver();
    }
}
