using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DebugMod.UI.Canvas;

public class CanvasScrollbar : CanvasNode
{
    public static int MIN_GRIP_HEIGHT => UICommon.ScaleHeight(30);

    private readonly CanvasButton grip;
    private readonly CanvasImage trackUpper;
    private readonly CanvasImage trackLower;
    private Texture2D trackTexture;

    public CanvasScrollView ScrollView { get; set; }

    public CanvasScrollbar(string name) : base(name)
    {
        OnUpdate += DoUpdate;

        grip = new CanvasButton("Grip") { Parent = this };
        grip.RemoveText();
        grip.RemoveHoverBorder();

        trackUpper = new CanvasImage("TrackUpper") { Parent = this };
        trackLower = new CanvasImage("TrackLower") { Parent = this };
    }

    protected override IEnumerable<CanvasNode> ChildList()
    {
        yield return trackUpper;
        yield return trackLower;
        yield return grip;
    }

    public override void Build()
    {
        Size = new Vector2((int)((Size.x - 1) / 2) * 2 + 1, Size.y);
        trackUpper.Size = trackLower.Size = new Vector2(Size.x, 0);

        if (trackTexture) UnityEngine.Object.Destroy(trackTexture);
        trackTexture = new Texture2D((int)Size.x, 1) { name = "DebugModScrollbarTrack" };
        Color[] colors = new Color[trackTexture.width];
        Array.Fill(colors, Color.clear);
        colors[trackTexture.width / 2] = UICommon.borderColor;
        trackTexture.SetPixels(colors);
        trackTexture.Apply();

        trackUpper.SetImage(trackTexture);
        trackLower.SetImage(trackTexture);

        float contentHeight = Mathf.Max(ScrollView.Content.Size.y, ScrollView.Size.y);
        float gripHeight = Size.y * ScrollView.Size.y / contentHeight;
        gripHeight = Mathf.Clamp(gripHeight, MIN_GRIP_HEIGHT, Size.y);
        grip.Size = new Vector2(Size.x, (int)gripHeight);

        base.Build();

        grip.AddEventTrigger(EventTriggerType.Drag, eventData =>
        {
            float available = Size.y - grip.Size.y;
            float y = Mathf.Clamp(grip.LocalPosition.y - eventData.delta.y, 0, available);
            ScrollView.SetScrollPercentage(available <= 0f ? 0f : y / available);
            UpdateGripPosition(y);
        });
    }

    private void DoUpdate()
    {
        float scrollableHeight = ScrollView.GetScrollableHeight();
        float percentage = scrollableHeight <= 0f ? 0f : -ScrollView.Content.LocalPosition.y / scrollableHeight;
        float y = Mathf.Clamp01(percentage) * (Size.y - grip.Size.y);
        UpdateGripPosition(y);
    }

    private void UpdateGripPosition(float y)
    {
        grip.LocalPosition = new Vector2(grip.LocalPosition.x, y);
        trackUpper.Size = new Vector2(trackUpper.Size.x, y);
        trackLower.LocalPosition = new Vector2(trackLower.LocalPosition.x, y + grip.Size.y);
        trackLower.Size = new Vector2(trackLower.Size.x, Size.y - y - grip.Size.y);
    }

    public override void Destroy()
    {
        base.Destroy();
        if (!trackTexture) return;
        UnityEngine.Object.Destroy(trackTexture);
        trackTexture = null;
    }
}
