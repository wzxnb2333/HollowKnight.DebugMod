using System;
using DebugMod.Canvas;
using InControl;
using UnityEngine;

namespace DebugMod.InfoPanels
{
    public class BottomRightInfoPanel : InfoPanel
    {
        public override bool Active => true;

        public override void BuildPanel(GameObject canvas)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.LoadRawTextureData(new byte[] { 0x00, 0x00, 0x00, 0x00 });
            texture.Apply();

            panel = new CanvasPanel(canvas, texture, new Vector2(0f, 223f), Vector2.zero,
                new Rect(0f, 0f, 1f, 1f));
            panel.AddText("Right1 Label", "Session Time\nLoad\nHero Pos\nMove Raw", new Vector2(1285f, 747f),
                Vector2.zero, GUIController.Instance.arial);
            panel.AddText("Right1", string.Empty, new Vector2(1385f, 747f), Vector2.zero,
                GUIController.Instance.trajanNormal);
            panel.AddText("Right2 Label", "Move Vector\nKey Pressed\nMove Pressed\nInput X",
                new Vector2(1525f, 747f), Vector2.zero, GUIController.Instance.arial);
            panel.AddText("Right2", string.Empty, new Vector2(1625f, 747f), Vector2.zero,
                GUIController.Instance.trajanNormal);
            panel.AddText("Right3 Label", "Frame Counter\nGame Time Elapsed", new Vector2(1670f, 747f),
                Vector2.zero, GUIController.Instance.arial);
            panel.AddText("Right3", string.Empty, new Vector2(1800f, 747f), Vector2.zero,
                GUIController.Instance.trajanNormal);
            panel.FixRenderOrder();
        }

        public override void UpdatePanel()
        {
            if (panel == null) return;

            TimeSpan frameTime = TimeSpan.FromSeconds(BindableFunctions.frameCounter * 0.02);
            int minutes = Mathf.FloorToInt(Time.realtimeSinceStartup / 60f);
            int seconds = Mathf.FloorToInt(Time.realtimeSinceStartup - minutes * 60f);

            panel.GetText("Right1").UpdateText(string.Format("{0:00}:{1:00}", minutes, seconds) + "\n" +
                DebugMod.GetLoadTime() + "s\n" + InfoPanel.GetHeroPos() + "\n" +
                string.Format("L: {0} R: {1}", DebugMod.IH.inputActions.left.RawValue,
                    DebugMod.IH.inputActions.right.RawValue));
            panel.GetText("Right2").UpdateText(DebugMod.IH.inputActions.moveVector.Vector.x + ", " +
                DebugMod.IH.inputActions.moveVector.Vector.y + "\n" +
                InfoPanel.GetStringForBool(InputManager.AnyKeyIsPressed) + "\n" +
                InfoPanel.GetStringForBool(DebugMod.IH.inputActions.left.IsPressed ||
                                           DebugMod.IH.inputActions.right.IsPressed) + "\n" + DebugMod.IH.inputX);
            panel.GetText("Right3").UpdateText(BindableFunctions.frameCounter + "\n" +
                string.Format("{0:00}:{1:00}.{2:00}", frameTime.Minutes, frameTime.Seconds,
                    frameTime.Milliseconds / 10));
        }
    }
}
