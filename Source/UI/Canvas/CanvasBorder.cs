using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DebugMod.UI.Canvas;

public class CanvasBorder : CanvasNode
{
    private static readonly Dictionary<Args, Sprite> spriteCache = new();
    private Args args = new(Vector2.zero, UICommon.BORDER_THICKNESS, UICommon.borderColor, BorderSides.ALL);

    public int Thickness
    {
        get => args.thickness;
        set
        {
            if (args.thickness == value) return;
            args.thickness = value;
            DrawTexture();
        }
    }

    public Color Color
    {
        get => args.color;
        set
        {
            if (args.color == value) return;
            args.color = value;
            DrawTexture();
        }
    }

    public BorderSides Sides
    {
        get => args.sides;
        set
        {
            if (args.sides == value) return;
            args.sides = value;
            DrawTexture();
        }
    }

    public CanvasBorder(string name) : base(name) { }

    protected override void OnUpdateSize()
    {
        base.OnUpdateSize();
        if (args.size == Size) return;
        args.size = Size;
        DrawTexture();
    }

    protected override void OnUpdateParent()
    {
        base.OnUpdateParent();
        LocalPosition = Vector2.zero;
        TruncatePosition();
    }

    private void TruncatePosition()
    {
        Vector2 truncated = new((int)Position.x, (int)Position.y);
        if (Position != truncated) LocalPosition += truncated - Position;
    }

    public override void Build()
    {
        TruncatePosition();
        if ((Size.x == 0 || Size.y == 0) && Parent != null) Size = Parent.Size;

        if (Size.x <= 0 || Size.y <= 0)
        {
            DebugMod.instance.LogWarn($"Non-positive size for border {GetQualifiedName()}, clamped to 1");
            Size = new Vector2(Math.Max(Size.x, 1f), Math.Max(Size.y, 1f));
        }

        base.Build();
        DrawTexture();
    }

    private void DrawTexture()
    {
        if (!gameObject) return;

        if (!spriteCache.TryGetValue(args, out Sprite sprite))
        {
            Texture2D tex = new((int)Size.x, (int)Size.y, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point
            };

            Color[] colors = new Color[tex.width * tex.height];
            tex.SetPixels(colors);

            void FillRect(int x, int y, int width, int height)
            {
                colors = new Color[width * height];
                for (int i = 0; i < colors.Length; i++) colors[i] = Color;
                tex.SetPixels(x, y, width, height, colors);
            }

            int thickness = Math.Min(Thickness, Math.Min(tex.width, tex.height));
            if ((Sides & BorderSides.LEFT) != 0) FillRect(0, 0, thickness, tex.height);
            if ((Sides & BorderSides.RIGHT) != 0) FillRect(tex.width - thickness, 0, thickness, tex.height);
            if ((Sides & BorderSides.TOP) != 0) FillRect(0, tex.height - thickness, tex.width, thickness);
            if ((Sides & BorderSides.BOTTOM) != 0) FillRect(0, 0, tex.width, thickness);

            tex.Apply();
            sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
            spriteCache.Add(args, sprite);
        }

        Image image = gameObject.GetComponent<Image>() ?? gameObject.AddComponent<Image>();
        image.sprite = sprite;
    }

    internal static void ClearCache()
    {
        foreach (Sprite sprite in spriteCache.Values)
        {
            if (!sprite) continue;
            Texture texture = sprite.texture;
            UnityEngine.Object.Destroy(sprite);
            if (texture) UnityEngine.Object.Destroy(texture);
        }

        spriteCache.Clear();
    }

    private struct Args : IEquatable<Args>
    {
        public Vector2 size;
        public int thickness;
        public Color color;
        public BorderSides sides;

        public Args(Vector2 size, int thickness, Color color, BorderSides sides)
        {
            this.size = size;
            this.thickness = thickness;
            this.color = color;
            this.sides = sides;
        }

        public bool Equals(Args other)
        {
            return size.Equals(other.size) && thickness == other.thickness && color.Equals(other.color) &&
                   sides == other.sides;
        }

        public override bool Equals(object obj) => obj is Args other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = size.GetHashCode();
                hash = (hash * 397) ^ thickness;
                hash = (hash * 397) ^ color.GetHashCode();
                return (hash * 397) ^ (int)sides;
            }
        }
    }
}

[Flags]
public enum BorderSides
{
    ALL = LEFT | RIGHT | TOP | BOTTOM,
    LEFT = 1 << 0,
    RIGHT = 1 << 1,
    TOP = 1 << 2,
    BOTTOM = 1 << 3
}
