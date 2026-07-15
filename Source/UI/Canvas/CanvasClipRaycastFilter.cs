using UnityEngine;
using UnityEngine.UI;

namespace DebugMod.UI.Canvas;

internal sealed class CanvasClipRaycastFilter : MonoBehaviour, ICanvasRaycastFilter
{
    internal CanvasNode Node;

    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        return Node == null || Node.IsPointWithinClip(screenPoint);
    }
}
