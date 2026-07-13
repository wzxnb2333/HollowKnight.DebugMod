using System;
using System.Collections.Generic;
using DebugMod.UI.Canvas;
using UnityEngine;

namespace DebugMod.UI
{
    public sealed class ConsolePanel : CanvasPanel
    {
        private const int MaxLines = 15;
        private readonly List<CanvasText> lines = new List<CanvasText>();

        public static ConsolePanel Instance { get; private set; }

        public static void BuildPanel()
        {
            Instance?.Destroy();
            Instance = new ConsolePanel();
            Instance.Build();
            Instance.Refresh();
        }

        private ConsolePanel() : base(nameof(ConsolePanel))
        {
            LocalPosition = new Vector2(UICommon.ScreenMargin,
                Screen.height - UICommon.ScreenMargin - UICommon.ConsoleHeight);
            Size = new Vector2(UICommon.LeftSideWidth, UICommon.ConsoleHeight);

            float lineHeight = (Size.y - UICommon.Margin * 2f) / MaxLines;
            for (int i = 0; i < MaxLines; i++)
            {
                CanvasText line = Add(new CanvasText("Line" + i));
                line.LocalPosition = new Vector2(UICommon.Margin, UICommon.Margin + lineHeight * i);
                line.Size = new Vector2(Size.x - UICommon.Margin * 2f, lineHeight);
                line.Alignment = TextAnchor.MiddleLeft;
                lines.Add(line);
            }
        }

        public void Refresh()
        {
            if (lines.Count == 0) return;

            List<string> wrapped = new List<string>();
            foreach (string message in Console.History)
            {
                Wrap(message, wrapped);
            }

            int source = Math.Max(0, wrapped.Count - MaxLines);
            for (int i = 0; i < lines.Count; i++)
            {
                lines[i].Text = source < wrapped.Count ? wrapped[source++] : string.Empty;
            }
        }

        private void Wrap(string message, ICollection<string> output)
        {
            if (string.IsNullOrEmpty(message))
            {
                output.Add(string.Empty);
                return;
            }

            string remaining = message;
            while (remaining.Length > 0)
            {
                int wrap = WrapIndex(remaining);
                if (wrap < 0)
                {
                    output.Add(remaining);
                    return;
                }

                int split = remaining.LastIndexOf(' ', wrap, wrap + 1);
                if (split <= 0) split = Math.Max(1, wrap);

                output.Add(remaining.Substring(0, split));
                remaining = remaining.Substring(split).TrimStart();
            }
        }

        private int WrapIndex(string message)
        {
            CanvasText text = lines[0];
            int width = 0;
            for (int i = 0; i < message.Length; i++)
            {
                text.Font.GetCharacterInfo(message[i], out CharacterInfo character, text.FontSize);
                width += character.advance;
                if (width >= text.Size.x) return i;
            }

            return -1;
        }
    }
}
