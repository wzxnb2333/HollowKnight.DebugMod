using System;
using System.Collections.Generic;
using System.IO;
using DebugMod.UI;
using UnityEngine;

namespace DebugMod
{
    public static class Console
    {
        private static readonly List<string> history = new List<string>();

        internal static IReadOnlyList<string> History => history;

        public static void BuildMenu(GameObject canvas)
        {
            ConsolePanel.BuildPanel();
        }

        public static void Update()
        {
            if (ConsolePanel.Instance == null) return;

            ConsolePanel.Instance.ActiveSelf = DebugMod.settings.ConsoleVisible && !GUIController.HidePanels();
        }

        public static void Reset()
        {
            history.Clear();
            ConsolePanel.Instance?.Refresh();
        }

        public static void AddLine(string chatLine)
        {
            if (chatLine == null) return;

            while (history.Count >= 1000)
            {
                history.RemoveAt(0);
            }

            history.Add(chatLine);
            ConsolePanel.Instance?.Refresh();
        }

        public static void SaveHistory()
        {
            try
            {
                File.WriteAllLines("console.txt", history);
                AddLine("Written history to console.txt");
            }
            catch (Exception exception)
            {
                DebugMod.instance.LogError("[CONSOLE] Unable to write console history: " + exception);
                AddLine("Unable to write console history");
            }
        }
    }
}
