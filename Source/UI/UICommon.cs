using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DebugMod.Helpers;
using DebugMod.UI.Canvas;
using UnityEngine;

namespace DebugMod.UI
{
    public static class UICommon
    {
        public const int BORDER_THICKNESS = 1;

        public static int RightSideWidth => Mathf.Clamp(ScaleWidth(450), 420, 600);
        public static int LeftSideWidth => Mathf.Clamp(ScaleWidth(600), 420, 600);
        public static int SaveStatePanelWidth => Mathf.Clamp(ScaleWidth(500), 420, 600);
        public static int MainPanelHeight => ScaleHeight(650);
        public static int ConsoleHeight => ScaleHeight(250);
        public static int InfoPanelHeight => ScaleHeight(DebugMod.settings.CurrentInfoPanelName == InfoPanel.MinimalInfoPanelName ? 180 : 500);
        public static int Margin => Math.Max(3, ScaleHeight(6));
        public static int ScreenMargin => Math.Max(5, ScaleHeight(10));
        public static int ControlHeight => Math.Max(18, ScaleHeight(25));
        public static int FontSize => Math.Max(10, ScaleHeight(13));

        public static readonly Color baseColor = RGB(36, 39, 58);
        public static readonly Color strongColor = RGB(73, 77, 100);
        public static readonly Color borderColor = RGB(202, 211, 245);
        public static readonly Color accentColor = RGB(138, 173, 244);
        public static readonly Color highlightColor = RGB(245, 169, 127);
        public static readonly Color textColor = Color.white;
        public static readonly Color iconColor = MakeGrayscale(borderColor);

        public static readonly Texture2D panelBG = SolidColor(baseColor, 100);
        public static readonly Texture2D panelStrongBG = SolidColor(strongColor, 220);
        public static readonly Texture2D dialogBG = SolidColor(baseColor);
        public static readonly Texture2D clearBG = SolidColor(baseColor, 0);

        public static Font trajanBold;
        public static Font trajanNormal;
        public static Font arial;

        public static readonly Dictionary<string, Texture2D> images = new Dictionary<string, Texture2D>();

        public static int ScaleWidth(int value) => (int)(value * Screen.width / 1920f);
        public static int ScaleHeight(int value) => (int)(value * Screen.height / 1080f);

        public static CanvasImage AddBackground(CanvasPanel panel)
        {
            CanvasImage background = panel.Add(new CanvasImage("Background"));
            background.IsBackground = true;
            background.SetImage(panelBG);
            background.AddBorder();
            return background;
        }

        public static void LoadResources()
        {
            foreach (Font font in Resources.FindObjectsOfTypeAll<Font>())
            {
                if (font == null) continue;
                if (font.name == "TrajanPro-Bold") trajanBold = font;
                if (font.name == "TrajanPro-Regular") trajanNormal = font;
            }

            arial = Localization.GetUiFont();
            if (Localization.IsSimplifiedChinese)
            {
                trajanBold = arial;
                trajanNormal = arial;
            }
            else
            {
                if (trajanBold == null) trajanBold = arial;
                if (trajanNormal == null) trajanNormal = arial;
            }

            if (arial == null)
            {
                DebugMod.instance?.LogError("Could not load a UI font");
            }

            if (images.Count != 0) return;

            foreach (string resourceName in Assembly.GetExecutingAssembly().GetManifestResourceNames())
            {
                if (!resourceName.StartsWith("DebugMod.Images.", StringComparison.Ordinal)) continue;

                try
                {
                    using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
                    if (stream == null) continue;
                    byte[] buffer = new byte[stream.Length];
                    int offset = 0;
                    while (offset < buffer.Length)
                    {
                        int read = stream.Read(buffer, offset, buffer.Length - offset);
                        if (read == 0) break;
                        offset += read;
                    }

                    Texture2D texture = new Texture2D(1, 1);
                    texture.LoadImage(buffer);
                    string[] parts = resourceName.Split('.');
                    images[parts[parts.Length - 2]] = texture;
                }
                catch (Exception exception)
                {
                    DebugMod.instance?.LogError($"Failed to load image {resourceName}: {exception}");
                }
            }
        }

        private static Color RGB(int red, int green, int blue) => new Color(red / 255f, green / 255f, blue / 255f);

        private static Color MakeGrayscale(Color color)
        {
            Color.RGBToHSV(color, out _, out _, out float value);
            return new Color(value, value, value);
        }

        private static Texture2D SolidColor(Color color, int alpha = 255)
        {
            color.a = alpha / 255f;
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }
    }
}
