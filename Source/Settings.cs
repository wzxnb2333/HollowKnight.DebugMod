using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace DebugMod
{
    public enum UiLanguageMode
    {
        English,
        SimplifiedChinese,
        FollowGame
    }

    [Serializable]
    public sealed class KeyBindEntry
    {
        public string Key;
        public int KeyCode;
    }

    [Serializable]
    public class GlobalSettings
    {
        [NonSerialized]
        public Dictionary<string, KeyCode> binds = new Dictionary<string, KeyCode>();

        public KeyBindEntry[] entries = new KeyBindEntry[0];

        [NonSerialized]
        public readonly string ModBaseDirectory = Path.Combine(Application.persistentDataPath, "DebugModData");

        public bool ConsoleVisible = true;
        public bool EnemiesPanelVisible = true;
        public bool HelpPanelVisible = true;
        public bool InfoPanelVisible = true;
        [Obsolete]
        public bool MinInfoPanelVisible = true;
        public string CurrentInfoPanelName = "";
        public bool SaveStatePanelVisible = true;
        public bool SaveStatePanelExpanded;
        public bool TopMenuVisible = true;
        public bool AllUiSuppressed;
        public UiLanguageMode UiLanguage = UiLanguageMode.English;
        public string MainPanelCurrentTab = "Gameplay";
        public bool FirstRun = true;
        public bool NumPadForSaveStates;
        public int ShowHitBoxes;
        public int MaxSaveStates = 10;
        public int MaxSavePages = 10;
        public float AmountToMove = 0.1f;
        public float NoClipSpeedModifier = 1f;
        public bool ShowCursorWhileUnpaused;
        public bool SaveStateGlitchFixes = true;
        public bool ClearSaveStatePanel;
        public float PanthLoadDelay = 0.05f;
    }

    internal static class SettingsStorage
    {
        private const string FileName = "Settings 1.2.2.1.json";

        internal static GlobalSettings Load()
        {
            GlobalSettings settings = new GlobalSettings();
            string path = GetPath(settings);
            if (!File.Exists(path)) return settings;

            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8).Trim();
                if (json.Length < 2 || json[0] != '{' || json[json.Length - 1] != '}')
                    throw new InvalidDataException("Settings file is not a JSON object");

                JsonUtility.FromJsonOverwrite(json, settings);
                settings.binds = new Dictionary<string, KeyCode>();
                if (settings.entries != null)
                {
                    foreach (KeyBindEntry entry in settings.entries)
                    {
                        if (entry != null && !string.IsNullOrEmpty(entry.Key))
                            settings.binds[entry.Key] = (KeyCode)entry.KeyCode;
                    }
                }
                return settings;
            }
            catch (Exception exception)
            {
                string backup = TryBackupCorruptFile(path);
                if (DebugMod.instance != null)
                {
                    if (backup != null)
                        DebugMod.instance.LogWarn("Invalid settings moved to " + backup + ": " + exception.Message);
                    else
                        DebugMod.instance.LogWarn("Invalid settings ignored; using defaults: " + exception.Message);
                }
                return new GlobalSettings();
            }
        }

        private static string TryBackupCorruptFile(string path)
        {
            try
            {
                string basePath = path + ".corrupt-" + DateTime.Now.ToString("yyyyMMdd-HHmmssfff");
                string backup = basePath;
                int suffix = 2;
                while (File.Exists(backup)) backup = basePath + "-" + suffix++;
                File.Move(path, backup);
                return backup;
            }
            catch (Exception exception)
            {
                if (DebugMod.instance != null)
                    DebugMod.instance.LogWarn("Unable to back up invalid settings: " + exception.Message);
                return null;
            }
        }

        internal static void Save(GlobalSettings settings)
        {
            if (settings == null) return;

            Directory.CreateDirectory(settings.ModBaseDirectory);
            List<KeyBindEntry> entries = new List<KeyBindEntry>();
            foreach (KeyValuePair<string, KeyCode> bind in settings.binds)
            {
                entries.Add(new KeyBindEntry { Key = bind.Key, KeyCode = (int)bind.Value });
            }
            settings.entries = entries.ToArray();

            string path = GetPath(settings);
            string tempPath = path + ".tmp";
            File.WriteAllText(tempPath, JsonUtility.ToJson(settings, true), new UTF8Encoding(false));
            if (File.Exists(path)) File.Replace(tempPath, path, null);
            else File.Move(tempPath, path);
        }

        private static string GetPath(GlobalSettings settings)
        {
            return Path.Combine(settings.ModBaseDirectory, FileName);
        }
    }
}
