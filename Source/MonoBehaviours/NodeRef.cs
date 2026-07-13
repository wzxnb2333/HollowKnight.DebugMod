using DebugMod.UI.Canvas;
using UnityEngine;

namespace DebugMod.MonoBehaviours;

// Exposes the owning node to Unity Explorer and other runtime inspectors.
public class NodeRef : MonoBehaviour
{
    public CanvasNode node;
}
