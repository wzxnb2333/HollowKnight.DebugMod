using System;
using System.Collections.Generic;
using DebugMod.Canvas;
using UnityEngine;

namespace DebugMod.InfoPanels
{
    public class CustomInfoPanel : TogglableInfoPanel
    {
        public bool ShowSprite;

        protected List<PanelEntry> PanelBuildInfo = new List<PanelEntry>();

        private Dictionary<string, Func<string>> UpdateActions;

        public CustomInfoPanel(string Name, bool ShowSprite) : base(Name)
        {
            this.ShowSprite = ShowSprite;
        }

        public override void BuildPanel(GameObject canvas)
        {
            Texture2D texture;
            Vector2 position;
            Rect source;

            if (ShowSprite)
            {
                texture = GUIController.Instance.images["StatusPanelBG"];
                position = new Vector2(0f, 223f);
                source = new Rect(0f, 0f, texture.width, texture.height);
            }
            else
            {
                texture = new Texture2D(1, 1);
                texture.LoadRawTextureData(new byte[] { 0x00, 0x00, 0x00, 0x00 });
                texture.Apply();
                position = new Vector2(130f, 230f);
                source = new Rect(0f, 0f, 1f, 1f);
            }

            panel = new CanvasPanel(canvas, texture, position, Vector2.zero, source);
            UpdateActions = new Dictionary<string, Func<string>>();
            int counter = 0;

            foreach (PanelEntry entry in PanelBuildInfo)
            {
                panel.AddText($"Label-{counter++}", entry.Label, new Vector2(entry.XLabel, entry.Y),
                    Vector2.zero, GUIController.Instance.arial, 15);
                string infoName = $"Info-{counter}";
                panel.AddText(infoName, string.Empty, new Vector2(entry.XInfo, entry.Y + 4f), Vector2.zero,
                    GUIController.Instance.trajanNormal);
                UpdateActions.Add(infoName, entry.TextFunc);
            }

            panel.FixRenderOrder();
        }

        public override void UpdatePanel()
        {
            if (panel == null || UpdateActions == null) return;

            foreach (KeyValuePair<string, Func<string>> action in UpdateActions)
            {
                panel.GetText(action.Key).UpdateText(action.Value());
            }
        }

        public void AddInfo(float xLabel, float xInfo, float y, string label, Func<string> textFunc)
        {
            PanelBuildInfo.Add(new PanelEntry(xLabel, xInfo, y, label, textFunc));
        }

        protected sealed class PanelEntry
        {
            internal readonly float XLabel;
            internal readonly float XInfo;
            internal readonly float Y;
            internal readonly string Label;
            internal readonly Func<string> TextFunc;

            internal PanelEntry(float xLabel, float xInfo, float y, string label, Func<string> textFunc)
            {
                XLabel = xLabel;
                XInfo = xInfo;
                Y = y;
                Label = label;
                TextFunc = textFunc;
            }
        }
    }
}
