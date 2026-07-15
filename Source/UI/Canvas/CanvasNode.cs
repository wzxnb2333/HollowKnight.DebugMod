using DebugMod.MonoBehaviours;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

namespace DebugMod.UI.Canvas;

public abstract class CanvasNode
{
    internal static readonly List<CanvasNode> allNodes = [];

    private CanvasNode parent;
    private Vector2 localPosition;
    private Vector2 size;
    private bool activeSelf = true;

    protected GameObject gameObject;
    protected RectTransform transform;
    protected EventTrigger eventTrigger;

    internal int childCount = 1;

    public string Name { get; set; }

    public CanvasNode Parent
    {
        get => parent;
        set
        {
            if (parent != value)
            {
                parent = value;
                OnUpdateParent();
            }
        }
    }

    public Vector2 LocalPosition
    {
        get => localPosition;
        set
        {
            if (localPosition != value)
            {
                localPosition = value;
                OnUpdateLocalPosition();
            }
        }
    }

    public Vector2 Position => LocalPosition + (Parent?.Position ?? Vector2.zero);

    public Vector2 Size
    {
        get => size;
        set
        {
            if (size != value)
            {
                size = value;
                OnUpdateSize();
            }
        }
    }

    public bool ActiveSelf
    {
        get => activeSelf;
        set
        {
            if (activeSelf != value)
            {
                activeSelf = value;
                OnUpdateActive();
            }
        }
    }

    public bool ActiveInHierarchy => ActiveSelf && (Parent?.ActiveInHierarchy ?? true);
    public GameObject GameObject => gameObject;
    protected virtual bool Interactable => true;

    public event Action OnUpdate;

    protected CanvasNode(string name)
    {
        Name = name;
    }

    protected virtual IEnumerable<CanvasNode> ChildList()
    {
        yield break;
    }

    public IEnumerable<CanvasNode> Subtree()
    {
        yield return this;

        foreach (CanvasNode child in ChildList())
        {
            foreach (CanvasNode node in child.Subtree())
            {
                yield return node;
            }
        }
    }

    protected virtual void OnUpdateLocalPosition()
    {
        if (gameObject) UpdateAnchoredPosition();
    }

    protected virtual void OnUpdateSize()
    {
        if (gameObject) UpdateSizeDelta();
    }

    protected virtual void OnUpdateActive()
    {
        if (gameObject) gameObject.SetActive(ActiveSelf);
    }

    protected virtual void OnUpdateParent()
    {
        if (gameObject)
        {
            gameObject.transform.SetParent(GetParentTransform(), false);
            UpdateClipRect();
        }

        OnUpdateActive();
    }

    public virtual void Build()
    {
        gameObject = new GameObject(Name);
        gameObject.transform.SetParent(GetParentTransform(), false);

        gameObject.AddComponent<CanvasRenderer>();
        transform = gameObject.AddComponent<RectTransform>();
        transform.anchorMin = transform.anchorMax = new Vector2(0f, 1f);
        transform.pivot = new Vector2(0f, 1f);

        if (!Interactable)
        {
            CanvasGroup group = gameObject.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        NodeRef nodeRef = gameObject.AddComponent<NodeRef>();
        nodeRef.node = this;

        if (GetClipRect(out Rect unusedClipRect))
        {
            CanvasClipRaycastFilter filter = gameObject.AddComponent<CanvasClipRaycastFilter>();
            filter.Node = this;
        }

        gameObject.SetActive(ActiveSelf);
        UpdateAnchoredPosition();
        UpdateSizeDelta();
        UpdateClipRect();
        allNodes.Add(this);

        foreach (CanvasNode child in ChildList())
        {
            child.Build();
            childCount += child.childCount;
        }
    }

    private Transform GetParentTransform()
    {
        return Parent != null ? Parent.GameObject.transform : GUIController.Instance.canvas.transform;
    }

    private void UpdateAnchoredPosition()
    {
        transform.anchoredPosition = new Vector2(LocalPosition.x, -LocalPosition.y);
    }

    protected void UpdateSizeDelta()
    {
        transform.sizeDelta = Size;
    }

    private void UpdateClipRect()
    {
        CanvasRenderer renderer = gameObject.GetComponent<CanvasRenderer>();
        renderer.DisableRectClipping();
        if (ShouldClip(out Rect clipRect)) renderer.EnableRectClipping(clipRect);
    }

    public void Update()
    {
        try
        {
            OnUpdate?.Invoke();
        }
        catch (Exception e)
        {
            DebugMod.instance.LogError($"Error updating node {GetQualifiedName()}: {e}");
        }
    }

    public virtual void Destroy()
    {
        foreach (CanvasNode element in ChildList()) element.Destroy();

        if (gameObject)
        {
            Object.Destroy(gameObject);

            for (CanvasNode node = Parent; node != null; node = node.Parent)
            {
                node.childCount -= childCount;
            }
        }

        ActiveSelf = false;
        allNodes.Remove(this);
    }

    internal static void DestroyAll()
    {
        while (allNodes.Count > 0)
        {
            CanvasNode root = allNodes[0];
            while (root.Parent != null) root = root.Parent;
            root.Destroy();
        }

        CanvasBorder.ClearCache();
    }

    protected virtual bool GetClipRect(out Rect clipRect)
    {
        clipRect = default;
        return false;
    }

    protected bool ShouldClip(out Rect clipRect)
    {
        bool clip = GetClipRect(out clipRect);

        if (Parent != null && Parent.ShouldClip(out Rect parentRect))
        {
            clipRect = clip ? Intersect(clipRect, parentRect) : parentRect;
            return true;
        }

        return clip;
    }

    public bool IsMouseOver()
    {
        Rect bounds = new(Position.x, Screen.height - Position.y - Size.y, Size.x, Size.y);
        if (ShouldClip(out Rect clipRect))
        {
            clipRect = new Rect(clipRect.position + new Vector2(Screen.width / 2f, Screen.height / 2f), clipRect.size);
            bounds = Intersect(bounds, clipRect);
        }

        if (bounds.width <= 0f || bounds.height <= 0f) return false;

        bounds.x--;
        bounds.y--;
        bounds.width += 2;
        bounds.height += 2;
        return bounds.Contains(Input.mousePosition);
    }

    internal bool IsPointWithinClip(Vector2 screenPoint)
    {
        if (!ShouldClip(out Rect clipRect)) return true;
        clipRect.position += new Vector2(Screen.width / 2f, Screen.height / 2f);
        return clipRect.Contains(screenPoint);
    }

    private static Rect Intersect(Rect a, Rect b)
    {
        float xMin = Mathf.Max(a.xMin, b.xMin);
        float yMin = Mathf.Max(a.yMin, b.yMin);
        float xMax = Mathf.Min(a.xMax, b.xMax);
        float yMax = Mathf.Min(a.yMax, b.yMax);
        if (xMin >= xMax || yMin >= yMax) return new Rect(xMin, yMin, 0f, 0f);
        return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
    }

    public void AddEventTrigger<T>(EventTriggerType type, Action<T> callback) where T : BaseEventData
    {
        if (!gameObject)
        {
            DebugMod.instance.LogError("Cannot add event triggers before building");
            return;
        }

        eventTrigger ??= gameObject.AddComponent<EventTrigger>();
        EventTrigger.Entry entry = new() { eventID = type };
        entry.callback.AddListener(data => callback((T)data));
        eventTrigger.triggers.Add(entry);
    }

    public void AddEventTrigger(EventTriggerType type, Action<PointerEventData> callback)
        => AddEventTrigger<PointerEventData>(type, callback);

    internal string GetQualifiedName() => $"{Parent?.GetQualifiedName()}:{Name}";
}
