using System.Collections.Generic;
using UnityEngine;

namespace DebugMod.UI.Canvas;

public class CanvasScrollView : CanvasNode
{
    public static int ScrollSpeed => UICommon.ScaleHeight(40);

    private CanvasNode content;
    private float contentHeight;

    public CanvasNode Content => content;
    public Vector2 Margin { get; set; } = new(UICommon.BORDER_THICKNESS, UICommon.BORDER_THICKNESS);

    public CanvasScrollView(string name) : base(name)
    {
        OnUpdate += DoUpdate;
    }

    public T SetContent<T>(T value) where T : CanvasNode
    {
        content = value;
        content.Parent = this;
        return value;
    }

    protected override IEnumerable<CanvasNode> ChildList()
    {
        if (content != null) yield return content;
    }

    protected override bool GetClipRect(out Rect clipRect)
    {
        clipRect = new Rect(
            Position.x - Screen.width / 2f + Margin.x,
            Screen.height / 2f - Position.y - Size.y + Margin.y,
            Size.x - Margin.x * 2,
            Size.y - Margin.y * 2);
        return true;
    }

    private void DoUpdate()
    {
        if (content == null) return;

        if (!Mathf.Approximately(content.Size.y, contentHeight))
        {
            float scrollableHeight = GetScrollableHeight();
            float y = scrollableHeight < 0f ? 0f : Mathf.Max(content.LocalPosition.y, -scrollableHeight);
            content.LocalPosition = new Vector2(content.LocalPosition.x, y);
            contentHeight = content.Size.y;
        }

        if (!Mathf.Approximately(Input.mouseScrollDelta.y, 0f) && IsMouseOver())
        {
            float y = content.LocalPosition.y + Input.mouseScrollDelta.y * ScrollSpeed;
            y = Mathf.Clamp(y, Mathf.Min(-GetScrollableHeight(), 0f), 0f);
            content.LocalPosition = new Vector2(content.LocalPosition.x, Mathf.Round(y));
        }
    }

    public void SetScrollPercentage(float percentage)
    {
        percentage = Mathf.Clamp01(percentage);
        content.LocalPosition = new Vector2(content.LocalPosition.x, Mathf.Round(-percentage * Mathf.Max(GetScrollableHeight(), 0f)));
    }

    public float GetScrollableHeight() => content.Size.y - Size.y;
}
