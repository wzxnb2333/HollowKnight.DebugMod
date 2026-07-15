using System;
using System.IO;
using System.Collections.Generic;
using Modding;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

namespace DebugMod
{
    public enum UiLanguageMode
    {
        English,
        SimplifiedChinese,
        FollowGame
    }

    //Empty class required for DebugMod class definition
    public class SaveSettings : ModSettings {}

    [Serializable]
    public class KeyBinds
    {
        public Dictionary<string, string> binds_to_file = new Dictionary<string, string>();
    }
    
    public class GlobalSettings : ModSettings
    {
        //Save members
        [JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
        public Dictionary<string, KeyCode> binds = new Dictionary<string, KeyCode>();

        public readonly string ModBaseDirectory = Path.Combine(Application.persistentDataPath, "DebugModData");

        public bool ConsoleVisible = true;

        public bool EnemiesPanelVisible = true;

        public bool HelpPanelVisible = true;

        public bool InfoPanelVisible = true;

        [Obsolete]
        public bool MinInfoPanelVisible = true;
        public string CurrentInfoPanelName = "";

        public bool SaveStatePanelVisible = true;

        public bool SaveStatePanelExpanded = false;
        
        public bool TopMenuVisible = true;

        public bool AllUiSuppressed = false;

        [JsonConverter(typeof(StringEnumConverter))]
        public UiLanguageMode UiLanguage = UiLanguageMode.English;

        public string MainPanelCurrentTab = "Gameplay";

        public bool FirstRun = true;

        public bool NumPadForSaveStates = false;
        
        public int ShowHitBoxes;

        public int MaxSaveStates = 10;

        public int MaxSavePages = 10;

        public float AmountToMove = 0.1f;

        public float NoClipSpeedModifier = 1f;

        public bool ShowCursorWhileUnpaused = false;

        public bool SaveStateGlitchFixes = true;

        //TODO Get rid of this variable and implement an actual clear method
        public bool ClearSaveStatePanel = false;

        public float PanthLoadDelay = 0.05f;
    }
}
