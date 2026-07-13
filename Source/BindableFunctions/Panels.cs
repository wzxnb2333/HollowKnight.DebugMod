using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using DebugMod.Hitbox;
using DebugMod.MonoBehaviours;
using DebugMod.UI;
using GlobalEnums;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using Newtonsoft.Json;
using UnityEngine;
using Object = UnityEngine.Object;
using USceneManager = UnityEngine.SceneManagement.SceneManager;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace DebugMod
{
    public static partial class BindableFunctions
    {
        [BindableMethod(name = "Toggle All UI", category = "Mod UI", allowLock = false)]
        public static void ToggleAllPanels()
        {
            bool active = !(
                DebugMod.settings.InfoPanelVisible ||
                DebugMod.settings.EnemiesPanelVisible ||
                DebugMod.settings.TopMenuVisible ||
                DebugMod.settings.ConsoleVisible ||
                DebugMod.settings.SaveStatePanelVisible
                );

            DebugMod.settings.InfoPanelVisible = active;
            DebugMod.settings.TopMenuVisible = active;
            DebugMod.settings.EnemiesPanelVisible = active;
            DebugMod.settings.ConsoleVisible = active;
            DebugMod.settings.SaveStatePanelVisible = active;
            DebugMod.settings.HelpPanelVisible = active;
            DebugMod.settings.AllUiSuppressed = !active;
            EnemiesPanel.overlaysSuppressed = !active;
            GUIController.AllUiSuppressed = !active;

            if (!active && SaveStateManager.inSelectSlotState)
            {
                ConfirmDialog.Instance?.Hide();
                SaveStateManager.CancelSlotSelection();
            }

            if (active && (DebugMod.settings.EnemiesPanelVisible || EnemiesPanel.hpBars || EnemiesPanel.hitboxes))
            {
                EnemiesPanel.RefreshEnemyList();
            }
        }

        [BindableMethod(name = "Toggle Binds", category = "Mod UI")]
        public static void ToggleHelpPanel()
        {
            if (MainPanel.Instance != null)
            {
                MainPanel.Instance.OpenOrToggle(MainPanel.KeybindsTab);
            }
            else
            {
                DebugMod.settings.MainPanelCurrentTab = MainPanel.KeybindsTab;
                DebugMod.settings.TopMenuVisible = true;
            }
        }

        [BindableMethod(name = "Toggle Info", category = "Mod UI")]
        public static void ToggleInfoPanel()
        {
            DebugMod.settings.InfoPanelVisible = !DebugMod.settings.InfoPanelVisible;
        }

        [BindableMethod(name = "Toggle Top Menu", category = "Mod UI")]
        public static void ToggleTopRightPanel()
        {
            DebugMod.settings.TopMenuVisible = !DebugMod.settings.TopMenuVisible;
        }

        [BindableMethod(name = "Toggle Console", category = "Mod UI")]
        public static void ToggleConsole()
        {
            DebugMod.settings.ConsoleVisible = !DebugMod.settings.ConsoleVisible;
        }

        [BindableMethod(name = "Toggle Enemy Panel", category = "Mod UI")]
        public static void ToggleEnemyPanel()
        {
            DebugMod.settings.EnemiesPanelVisible = !DebugMod.settings.EnemiesPanelVisible;
            if (DebugMod.settings.EnemiesPanelVisible)
            {
                EnemiesPanel.RefreshEnemyList();
            }
        }

        //TODO: fix this function once theres an actual Clear Panel method
        [BindableMethod(name = "Toggle SaveState Panel", category = "Mod UI")]
        public static void ToggleSaveStatesPanel()
        {
            DebugMod.settings.SaveStatePanelVisible = !DebugMod.settings.SaveStatePanelVisible;
            if (!DebugMod.settings.SaveStatePanelVisible && SaveStateManager.inSelectSlotState)
            {
                ConfirmDialog.Instance?.Hide();
                SaveStateManager.CancelSlotSelection();
            }
        }

        // View handled in the InfoPanel classes
        [BindableMethod(name = "Info Panel Switch", category = "Mod UI")]
        public static void SwitchActiveInfoPanel()
        {
            InfoPanel.ToggleActivePanel();
        }
    }
}
