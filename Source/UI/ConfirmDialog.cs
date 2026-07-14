using System;
using DebugMod.Helpers;
using DebugMod.UI.Canvas;
using UnityEngine;

namespace DebugMod.UI
{
    public sealed class ConfirmDialog : CanvasDialog
    {
        public static ConfirmDialog Instance { get; private set; }

        private readonly CanvasText _prompt;
        private Action _accept = delegate { };
        private Action _reject = delegate { };

        public static void BuildPanel()
        {
            Instance = new ConfirmDialog();
            Instance.Build();
        }

        private ConfirmDialog() : base(nameof(ConfirmDialog))
        {
            Size = new Vector2(UICommon.ScaleWidth(220), 0);

            using PanelBuilder builder = new PanelBuilder(this);
            builder.DynamicLength = true;
            builder.Padding = UICommon.Margin;

            _prompt = builder.AppendFixed(new CanvasText("Prompt"), UICommon.ScaleHeight(36));
            _prompt.Alignment = TextAnchor.MiddleCenter;

            using PanelBuilder row = new PanelBuilder(builder.AppendFixed(new CanvasPanel("Buttons"), UICommon.ControlHeight));
            row.Horizontal = true;
            row.InnerPadding = UICommon.Margin;

            CanvasButton yes = row.AppendFlex(new CanvasButton("Yes"));
            yes.Text.Text = Localization.Get("CONFIRM_YES");
            yes.OnClicked += () =>
            {
                _accept();
                Hide();
            };

            CanvasButton no = row.AppendFlex(new CanvasButton("No"));
            no.Text.Text = Localization.Get("CONFIRM_NO");
            no.OnClicked += () =>
            {
                _reject();
                Hide();
            };
        }

        public void Toggle(CanvasNode anchor, string prompt, Action accept, Action reject = null)
        {
            if (!TryToggle(anchor)) return;
            _prompt.Text = prompt;
            _accept = accept ?? delegate { };
            _reject = reject ?? delegate { };
        }
    }
}
