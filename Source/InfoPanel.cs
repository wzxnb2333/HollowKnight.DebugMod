using System;
using System.Collections.Generic;
using DebugMod.Canvas;
using DebugMod.InfoPanels;
using DebugMod.UI;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace DebugMod
{
    /// <summary>
    /// Represents an info panel in the style of the standard info panel.
    /// </summary>
    public abstract class InfoPanel
    {
        public const string MainInfoPanelName = "DebugMod.MainInfoPanel";
        public const string MinimalInfoPanelName = "DebugMod.MinimalInfoPanel";

        protected CanvasPanel panel = null;

        public abstract bool Active { get; }
        public abstract void BuildPanel(GameObject canvas);
        public abstract void UpdatePanel();

        private static readonly Dictionary<string, InfoPanel> LegacyPanels =
            new Dictionary<string, InfoPanel>();
        private static readonly HashSet<InfoPanel> BuiltLegacyPanels = new HashSet<InfoPanel>();
        private static readonly Dictionary<string, CustomPanelDefinition> CustomPanelData =
            new Dictionary<string, CustomPanelDefinition>();
        private static readonly List<string> PanelOrder = new List<string>
        {
            MainInfoPanelName,
            MinimalInfoPanelName
        };
        private static GameObject LegacyCanvas;

        internal static IDictionary<string, CustomPanelDefinition> CustomPanels => CustomPanelData;

        public static void ToggleActivePanel()
        {
            int index = PanelOrder.IndexOf(settingsMode);
            settingsMode = PanelOrder[(index + 1) % PanelOrder.Count];
        }

        private static string settingsMode
        {
            get
            {
                if (!PanelOrder.Contains(DebugMod.settings.CurrentInfoPanelName))
                {
                    DebugMod.settings.CurrentInfoPanelName = MainInfoPanelName;
                }

                return DebugMod.settings.CurrentInfoPanelName;
            }
            set => DebugMod.settings.CurrentInfoPanelName = value;
        }

        public static void BuildInfoPanels(GameObject canvas)
        {
            _ = settingsMode;
            ResetLegacyPanels();
            InfoPanelView.BuildPanel();

            if (BuiltLegacyPanels.Count == LegacyPanels.Count) return;
            EnsureLegacyCanvas();
            foreach (InfoPanel legacyPanel in LegacyPanels.Values)
            {
                if (BuiltLegacyPanels.Contains(legacyPanel)) continue;

                legacyPanel.BuildPanel(LegacyCanvas);
                BuiltLegacyPanels.Add(legacyPanel);
                legacyPanel.panel?.SetActive(false, true);
            }
        }

        private static void ResetLegacyPanels()
        {
            foreach (InfoPanel legacyPanel in BuiltLegacyPanels)
            {
                legacyPanel.panel?.Destroy();
                legacyPanel.panel = null;
            }

            BuiltLegacyPanels.Clear();
        }

        internal static void Shutdown()
        {
            ResetLegacyPanels();
            if (LegacyCanvas == null) return;
            UnityEngine.Object.Destroy(LegacyCanvas);
            LegacyCanvas = null;
        }

        private static void EnsureLegacyCanvas()
        {
            if (LegacyCanvas != null) return;

            LegacyCanvas = new GameObject("DebugModLegacyInfoCanvas");
            UnityEngine.Canvas uiCanvas = LegacyCanvas.AddComponent<UnityEngine.Canvas>();
            uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            uiCanvas.pixelPerfect = true;
            uiCanvas.sortingOrder = short.MaxValue;

            CanvasScaler scaler = LegacyCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            LegacyCanvas.AddComponent<GraphicRaycaster>();
            UnityEngine.Object.DontDestroyOnLoad(LegacyCanvas);
        }

        public static void Update()
        {
            string mode = settingsMode;
            bool visible = DebugMod.settings.InfoPanelVisible && !GUIController.HidePanels();

            if (InfoPanelView.Instance != null)
            {
                InfoPanelView.Instance.SetMode(mode);
                InfoPanelView.Instance.ActiveSelf = visible && !LegacyPanels.ContainsKey(mode);
            }

            foreach (InfoPanel legacyPanel in LegacyPanels.Values)
            {
                if (legacyPanel.panel == null) continue;

                bool active = visible && legacyPanel.Active;
                if (legacyPanel.panel.active != active)
                {
                    legacyPanel.panel.SetActive(active, !active);
                }

                if (active) legacyPanel.UpdatePanel();
            }
        }

        [PublicAPI]
        public static void CreateCustomInfoPanel(string Name, bool ShowSprite)
        {
            AddCustomPanel(Name, new CustomPanelDefinition { ShowSprite = ShowSprite });
        }

        [PublicAPI]
        public static void AddInfoToPanel(string Name, float xLabel, float xInfo, float y, string label,
            Func<string> textFunc)
        {
            if (CustomPanelData.TryGetValue(Name, out CustomPanelDefinition definition))
            {
                definition.Entries.Add(new CustomInfoEntry(xLabel, xInfo, y, label, textFunc));
            }
            else
            {
                ((CustomInfoPanel)LegacyPanels[Name]).AddInfo(xLabel, xInfo, y, label, textFunc);
            }

            RequestRebuild();
        }

        [PublicAPI]
        public static void CreateSimpleInfoPanel(string Name, float sep)
        {
            AddCustomPanel(Name, new CustomPanelDefinition { SimpleSeparation = sep });
        }

        [PublicAPI]
        public static void AddInfoToSimplePanel(string Name, string label, Func<string> textFunc)
        {
            if (!CustomPanelData.TryGetValue(Name, out CustomPanelDefinition definition))
            {
                ((SimpleInfoPanel)LegacyPanels[Name]).AddInfo(label, textFunc);
                RequestRebuild();
                return;
            }

            definition.SimpleY += 20f;
            if (label != null || textFunc != null)
            {
                definition.Entries.Add(new CustomInfoEntry(10f, 10f + definition.SimpleSeparation,
                    definition.SimpleY, label ?? string.Empty, textFunc ?? (() => string.Empty)));
            }

            RequestRebuild();
        }

        [PublicAPI]
        public static void AddInfoPanel(string Name, TogglableInfoPanel p)
        {
            if (PanelOrder.Contains(Name))
            {
                throw new InvalidOperationException("A panel with this name already exists");
            }

            LegacyPanels.Add(Name, p);
            PanelOrder.Add(Name);
            RequestRebuild();
        }

        private static void AddCustomPanel(string name, CustomPanelDefinition definition)
        {
            if (name == null || name.Trim().Length == 0)
                throw new ArgumentException("Panel name is required", nameof(name));
            if (PanelOrder.Contains(name)) throw new InvalidOperationException("A panel with this name already exists");

            CustomPanelData.Add(name, definition);
            PanelOrder.Add(name);
            RequestRebuild();
        }

        private static void RequestRebuild()
        {
            GUIController.RequestMenuRebuild();
        }

        public static string GetTransState()
        {
            string state = HeroController.instance.transitionState.ToString();
            if (state == "WAITING_TO_ENTER_LEVEL") return "LOADING";
            if (state == "WAITING_TO_TRANSITION") return "WAITING";
            return state;
        }

        public static string GetHeroPos()
        {
            if (DebugMod.RefKnight == null) return string.Empty;
            Vector3 position = DebugMod.RefKnight.transform.position;
            return $"({position.x}, {position.y})";
        }

        public static string GetStringForBool(bool b) => b ? "✓" : "X";

        internal sealed class CustomPanelDefinition
        {
            internal readonly List<CustomInfoEntry> Entries = new List<CustomInfoEntry>();
            internal bool ShowSprite;
            internal float SimpleSeparation;
            internal float SimpleY = -10f;
        }

        internal sealed class CustomInfoEntry
        {
            internal readonly float XLabel;
            internal readonly float XInfo;
            internal readonly float Y;
            internal readonly string Label;
            internal readonly Func<string> Value;

            internal CustomInfoEntry(float xLabel, float xInfo, float y, string label, Func<string> value)
            {
                XLabel = xLabel;
                XInfo = xInfo;
                Y = y;
                Label = label;
                Value = value;
            }
        }
    }
}
