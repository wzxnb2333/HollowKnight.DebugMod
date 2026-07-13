using UnityEngine;

namespace DebugMod.UI.Canvas;

public class CanvasDialog : CanvasPanel
{
    private CanvasNode anchor;
    private Vector2 anchorPos;
    private bool initialClickEnded;

    public CanvasDialog(string name) : base(name)
    {
        ActiveSelf = false;
        OnUpdate += DoUpdate;

        UICommon.AddBackground(this);
        Get<CanvasImage>("Background").SetImage(UICommon.dialogBG);
    }

    private void DoUpdate()
    {
        if (initialClickEnded && !IsMouseOver() && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
        {
            Hide();
        }
        else if (anchor != null && (anchor.Position != anchorPos || !anchor.ActiveInHierarchy))
        {
            Hide();
        }

        if (Input.GetMouseButtonUp(0)) initialClickEnded = true;
    }

    protected bool TryToggle(CanvasNode value)
    {
        if (ActiveInHierarchy && anchor == value)
        {
            Hide();
            return false;
        }

        anchor = value;
        anchorPos = value.Position;
        initialClickEnded = false;

        float x = (int)(value.Position.x + value.Size.x - UICommon.Margin);
        float xOver = x + Size.x - (Screen.width - UICommon.Margin);
        if (xOver > 0) x -= xOver;

        float y = (int)(value.Position.y + value.Size.y - UICommon.Margin);
        float yOver = y + Size.y - (Screen.height - UICommon.Margin);
        if (yOver > 0) y -= yOver;

        LocalPosition = new Vector2(x, y);
        ActiveSelf = true;
        return true;
    }

    public void Hide()
    {
        anchor = null;
        ActiveSelf = false;
    }
}
