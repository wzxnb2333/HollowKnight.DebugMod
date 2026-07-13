using System;
using DebugMod.UI;
using UnityEngine;

namespace DebugMod
{
    public static class InfoPanel
    {
        public const string MainInfoPanelName = "DebugMod.MainInfoPanel";
        public const string MinimalInfoPanelName = "DebugMod.MinimalInfoPanel";

        public static void ToggleActivePanel()
        {
            settingsMode = settingsMode == MinimalInfoPanelName ? MainInfoPanelName : MinimalInfoPanelName;
        }

        private static string settingsMode
        {
            get
            {
                if (DebugMod.settings.CurrentInfoPanelName != MinimalInfoPanelName &&
                    DebugMod.settings.CurrentInfoPanelName != MainInfoPanelName)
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
            InfoPanelView.BuildPanel();
        }

        public static void Update()
        {
            if (InfoPanelView.Instance == null) return;
            InfoPanelView.Instance.ActiveSelf = DebugMod.settings.InfoPanelVisible && !GUIController.ForceHideUI();
            InfoPanelView.Instance.SetMode(settingsMode);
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

        public static string GetStringForBool(bool value) => value ? "✓" : "X";
    }
}
