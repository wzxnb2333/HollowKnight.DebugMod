using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
//we now use ienumerator so this is required (lost my mind over this)
using System.Collections;
using System.Linq;
using System.Security.Cryptography;
using BepInEx;
using DebugMod.UI;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using GlobalEnums;
using JetBrains.Annotations;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace DebugMod
{
    [BepInPlugin(PluginId, PluginName, PluginVersion)]
    public class DebugMod : BaseUnityPlugin
    {
        public const string PluginId = "io.github.themulhima.debugmod";
        public const string PluginName = "DebugMod";
        public const string PluginVersion = "1.4.10.5";

        public string GetVersion()
        {
            Assembly asm = typeof(DebugMod).Assembly;
            string ver = asm.GetName().Version.ToString();

            using var sha1 = SHA1.Create();
            using FileStream stream = File.OpenRead(asm.Location);

            byte[] hashBytes = sha1.ComputeHash(stream);

            string hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();

            return $"{ver}-{hash.Substring(0, 6)}";
        }

        private static GameManager _gm;
        private static InputHandler _ih;
        private static HeroController _hc;
        private static GameObject _refKnight;
        private static PlayMakerFSM _refKnightSlash;
        private static CameraController _refCamera;
        private static PlayMakerFSM _refDreamNail;
        private static Collider2D _refHeroCollider;
        private static Collider2D _refHeroBox;

        internal static GameManager GM => _gm != null ? _gm : (_gm = GameManager.instance);
        internal static InputHandler IH => _ih != null ? _ih : (_ih = GM.inputHandler);
        internal static HeroController HC => _hc != null ? _hc : (_hc = HeroController.instance);
        internal static GameObject RefKnight => _refKnight != null ? _refKnight : (_refKnight = HC.gameObject);
        internal static PlayMakerFSM RefKnightSlash => _refKnightSlash != null ? _refKnightSlash : (_refKnightSlash = RefKnight.transform.Find("Attacks/Slash").GetComponent<PlayMakerFSM>());
        internal static CameraController RefCamera => _refCamera != null ? _refCamera : (_refCamera = GM.cameraCtrl);
        internal static PlayMakerFSM RefDreamNail => _refDreamNail != null ? _refDreamNail : (_refDreamNail = FSMUtility.LocateFSM(RefKnight, "Dream Nail"));
        internal static Collider2D RefHeroCollider => _refHeroCollider != null ? _refHeroCollider : (_refHeroCollider = RefKnight.GetComponent<Collider2D>());
        internal static Collider2D RefHeroBox => _refHeroBox != null ? _refHeroBox : (_refHeroBox = RefKnight.transform.Find("HeroBox").GetComponent<Collider2D>());

        //used to stop hazard coros
        internal static IEnumerator CurrentHazardCoro;

        internal static IEnumerator CurrentInvulnCoro;


        internal static DebugMod instance;

        //internal static int NailDamage;

        public static GlobalSettings settings { get; set; } = new GlobalSettings();
        internal static readonly string SettingsPath = Path.Combine(Application.persistentDataPath, "DebugModData", "Settings.json");

        private Harmony _harmony;
        private bool _initialized;
        private bool _uiInitialized;
        private GameObject _uiObject;
        private GUIController _uiController;

        private static float _loadTime;
        private static float _unloadTime;
        private static bool _loadingChar;

        internal static bool stateOnDeath;
        internal static bool infiniteHP;
        internal static bool infiniteSoul;
        internal static bool playerInvincible;
        internal static bool noclip;
        internal static Vector3 noclipPos;
        internal static bool cameraFollow;
        internal static SaveStateManager saveStateManager;
        public static bool KeyBindLock;
        internal static bool TimeScaleActive;
        internal static float CurrentTimeScale = 1f;
        internal static bool PauseGameNoUIActive = false;
        internal static bool savestateFixes = true;
        public static bool overrideLoadLockout = false;

        internal static GameObject Panth1Prefab;
        internal static GameObject Panth2Prefab;
        internal static GameObject Panth3Prefab;
        internal static GameObject Panth4Prefab;
        internal static GameObject Panth5Prefab;

        internal static Dictionary<string, (string category, bool allowLock, Action method)> bindMethods = new();
        internal static Dictionary<string, (string category, bool allowLock, Action method)> AdditionalBindMethods = new();

        internal static Dictionary<KeyCode, int> alphaKeyDict = new Dictionary<KeyCode, int>();

        static int alphaStart;
        static int alphaEnd;
        
        private void Awake()
        {
            if (_initialized) return;

            _initialized = true;
            instance = this;
            LoadSettings();
            instance.Log("Initializing");

            float startTime = Time.realtimeSinceStartup;
            instance.Log("Building MethodInfo dict...");
            
            bindMethods.Clear();
            foreach (MethodInfo method in typeof(BindableFunctions).GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                object[] attributes = method.GetCustomAttributes(typeof(BindableMethod), false);

                if (attributes.Any())
                {
                    BindableMethod attr = (BindableMethod)attributes[0];
                    string name = attr.name;
                    string cat = attr.category;
                    bool allowLock = attr.allowLock;

                    bindMethods.Add(name, (cat, allowLock, (Action)Delegate.CreateDelegate(typeof(Action), method)));
                }
            }
            
            instance.Log("Done! Time taken: " + (Time.realtimeSinceStartup - startTime) + "s. Found " + bindMethods.Count + " methods");

            if (settings.FirstRun || settings.binds == null)
            {
                instance.Log("First run detected, setting default binds");

                settings.FirstRun = false;
                settings.binds = new();
                ResetKeyBinds();
            }

            if (settings.binds.TryGetValue("Toggle All UI", out KeyCode toggleKey) &&
                settings.binds.TryGetValue("Toggle Info", out KeyCode infoKey) &&
                toggleKey == KeyCode.F1 && infoKey == KeyCode.F2)
            {
                settings.binds["Toggle All UI"] = KeyCode.F2;
                settings.binds["Toggle Info"] = KeyCode.F1;
            }

            MigrateBind("Toggle Menu", "Toggle Top Menu");
            MigrateBind("Full/Min Info Switch", "Info Panel Switch");

            if (!Directory.Exists(settings.ModBaseDirectory)) 
            {
                Directory.CreateDirectory(settings.ModBaseDirectory);
            }

            RebuildSaveSlotKeys();
            
            
            saveStateManager = new SaveStateManager();
            ModHooks.AfterSavegameLoadHook += LoadCharacter;

            //ModHooks.HitInstanceHook += DoDamage;
            
            ModHooks.NewGameHook += NewCharacter;
            ModHooks.BeforeSceneLoadHook += OnLevelUnload;
            ModHooks.TakeHealthHook += PlayerDamaged;
            ModHooks.FinishedLoadingModsHook += InitializeUi;

            UnityEngine.SceneManagement.SceneManager.activeSceneChanged += LevelActivated;
            _harmony = new Harmony(PluginId);
            _harmony.PatchAll(typeof(DebugMod).Assembly);

            if (settings.ShowCursorWhileUnpaused)
            {
                BindableFunctions.SetAlwaysShowCursor();
            }

            KeyBindLock = false;
            TimeScaleActive = false;

        }

        private void InitializeUi()
        {
            if (_uiInitialized) return;

            _uiObject = new GameObject("DebugMod GUI");
            _uiController = _uiObject.AddComponent<GUIController>();
            Object.DontDestroyOnLoad(_uiObject);

            BossHandler.PopulateBossLists();
            _uiController.BuildMenus();
            Console.AddLine("New session started " + DateTime.Now);
            SceneWatcher.Init();
            DoTrollMenu();
            _uiInitialized = true;
        }

        #region Troll Menu
        private static int chooser;
        private static bool OpenedSave;
        private void DoTrollMenu()
        {
            chooser = Random.Range(1, 1000);
            OpenedSave = false;
            if (chooser != 1) return;
            GameObject DebugEasterEgg = new GameObject("DebugEasterEgg");
            Object.DontDestroyOnLoad(DebugEasterEgg);
        }

        [HarmonyPatch(typeof(MenuStyleTitle), nameof(MenuStyleTitle.SetTitle))]
        [HarmonyPrefix]
        private static bool FixMenuTitle(MenuStyleTitle __instance, int index)
        {
            if (GameObject.Find("DebugEasterEgg") == null || OpenedSave) return true;

            instance.Log("Running");
            MenuStyleTitle.TitleSpriteCollection spriteCollection =
                index < 0 || index >= __instance.TitleSprites.Length
                    ? __instance.DefaultTitleSprite
                    : __instance.TitleSprites[index];

            Texture2D realTitleTexture = new Texture2D(1, 1);
            using (Stream stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("DebugMod.Images.SilkNever.png"))
            {
                byte[] bytes = new byte[stream.Length];
                stream.Read(bytes, 0, bytes.Length);
                realTitleTexture.LoadImage(bytes, false);
                realTitleTexture.name = "SilkNever";
            }

            __instance.Title.sprite = Sprite.Create(realTitleTexture,
                new Rect(0, 0, realTitleTexture.width, realTitleTexture.height),
                new Vector2(0.5f, 0.5f), spriteCollection.Default.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            return false;
        }

        [HarmonyPatch(typeof(SetVersionNumber), "Start")]
        [HarmonyPostfix]
        private static void ChangeVersionNumber(SetVersionNumber __instance)
        {
            if (GameObject.Find("DebugEasterEgg") == null) return;

            Text textUi = AccessTools.Field(typeof(SetVersionNumber), "textUi").GetValue(__instance) as Text;

            if (textUi == null) return;

            textUi.text = OpenedSave ? Constants.GAME_VERSION : "1.2.2.1";
        }

        #endregion


        internal static void ResetKeyBinds()
        {
            settings.binds.Clear();

            settings.binds.Add("Toggle All UI", KeyCode.F2);
            settings.binds.Add("Toggle Info", KeyCode.F1);
            settings.binds.Add("Toggle Top Menu", KeyCode.F3);
            settings.binds.Add("Toggle Console", KeyCode.F4);
            settings.binds.Add("Info Panel Switch", KeyCode.F6);
            settings.binds.Add("Force Camera Follow", KeyCode.F8);
            settings.binds.Add("Toggle Enemy Panel", KeyCode.F9);
            settings.binds.Add("Toggle Binds", KeyCode.BackQuote);
            settings.binds.Add("Nail Damage +4", KeyCode.Equals);
            settings.binds.Add("Nail Damage -4", KeyCode.Minus);
            settings.binds.Add("Increase Timescale", KeyCode.KeypadPlus);
            settings.binds.Add("Decrease Timescale", KeyCode.KeypadMinus);
            settings.binds.Add("Zoom In", KeyCode.PageUp);
            settings.binds.Add("Zoom Out", KeyCode.PageDown);
        }

        internal static void SetNumPadForSaveStates(bool enabled)
        {
            settings.NumPadForSaveStates = enabled;
            RebuildSaveSlotKeys();
            instance?.SaveSettings();
        }

        private static void RebuildSaveSlotKeys()
        {
            alphaStart = (int)(settings.NumPadForSaveStates ? KeyCode.Keypad0 : KeyCode.Alpha0);
            alphaEnd = (int)(settings.NumPadForSaveStates ? KeyCode.Keypad9 : KeyCode.Alpha9);
            alphaKeyDict.Clear();

            int slot = 0;
            for (int key = alphaStart; key <= alphaEnd; key++)
            {
                alphaKeyDict[(KeyCode)key] = slot++;
            }
        }

        private static void MigrateBind(string oldName, string newName)
        {
            if (!settings.binds.TryGetValue(oldName, out KeyCode key)) return;
            if (!settings.binds.ContainsKey(newName)) settings.binds[newName] = key;
            settings.binds.Remove(oldName);
        }

        private void LoadSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
                if (!File.Exists(SettingsPath)) return;

                settings = JsonConvert.DeserializeObject<GlobalSettings>(File.ReadAllText(SettingsPath)) ?? new GlobalSettings();
                settings.binds ??= new Dictionary<string, KeyCode>();
                if (string.IsNullOrWhiteSpace(settings.MainPanelCurrentTab) ||
                    (settings.MainPanelCurrentTab != MainPanel.GameplayTab &&
                     settings.MainPanelCurrentTab != MainPanel.ItemsTab &&
                     settings.MainPanelCurrentTab != MainPanel.KeybindsTab))
                {
                    settings.MainPanelCurrentTab = MainPanel.GameplayTab;
                }
                instance.Log("Loaded settings");
            }
            catch (Exception exception)
            {
                settings = new GlobalSettings();
                instance.LogError("Unable to load settings: " + exception);
            }
        }

        private void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
                File.WriteAllText(SettingsPath, JsonConvert.SerializeObject(settings, Formatting.Indented));
                instance.Log("Saved settings");
            }
            catch (Exception exception)
            {
                instance.LogError("Unable to save settings: " + exception);
            }
        }

        private int PlayerDamaged(int damageAmount)
        {

            int damage = infiniteHP ? 0 : damageAmount;
            if (stateOnDeath && (PlayerData.instance.health - damage <= 0))
            {
                saveStateManager.LoadSaveState(SaveStateType.Memory);
                Console.AddLine("Lethal damage prevented, savestate loading");
                return 0;
            }
            return damage;
        }

        //save coros so they can be forcibly stopped
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.HazardRespawn))]
        [HarmonyPostfix]
        private static void OnHazardRespawn(IEnumerator __result)
        {
            CurrentHazardCoro = __result;
        }

        [HarmonyPatch(typeof(HeroController), "Invulnerable")]
        [HarmonyPostfix]
        private static void OnInvulnerable(IEnumerator __result)
        {
            CurrentInvulnCoro = __result;
        }
        private void NewCharacter() => LoadCharacter(null);

        private void LoadCharacter(SaveGameData saveGameData)
        {
            OpenedSave = true;
            var DebugEasterEggChecker = GameObject.Find("DebugEasterEgg");
            if (DebugEasterEggChecker != null) GameObject.Destroy(DebugEasterEggChecker);

            //NailDamage = saveGameData?.playerData.nailDamage ?? 5;
            
            Console.Reset();
            EnemiesPanel.Reset();
            DreamGate.Reset();

            playerInvincible = false;
            infiniteHP = false;
            infiniteSoul = false;
            noclip = false;

            _loadingChar = true;
        }

        private void LevelActivated(Scene sceneFrom, Scene sceneTo)
        {
            string sceneName = sceneTo.name;

            if (sceneName == "GG_Atrium")
            {
                CachePantheonPrefab(ref Panth1Prefab, "GG_Challenge_Door (1)");
                CachePantheonPrefab(ref Panth2Prefab, "GG_Challenge_Door (2)");
                CachePantheonPrefab(ref Panth3Prefab, "GG_Challenge_Door (3)");
                CachePantheonPrefab(ref Panth4Prefab, "GG_Challenge_Door (4)");
            }
            else if (sceneName == "GG_Atrium_Roof")
            {
                CachePantheonPrefab(ref Panth5Prefab, "GG_Final_Challenge_Door");
            }
            
            if (_loadingChar)
            {
                TimeSpan timeSpan = TimeSpan.FromSeconds(PlayerData.instance.playTime);
                string text = string.Format("{0:00}.{1:00}", Math.Floor(timeSpan.TotalHours), timeSpan.Minutes);
                int profileID = PlayerData.instance.profileID;
                Console.AddLine("New savegame loaded. Profile playtime " + text + " Completion: " + PlayerData.instance.completionPercentage + " Save slot: " + profileID + " Game Version: " + PlayerData.instance.version);
                _loadingChar = false;
            }

            if (_uiInitialized && GM.IsGameplayScene())
            {
                _loadTime = Time.realtimeSinceStartup;
                Console.AddLine("New scene loaded: " + sceneName);
                EnemiesPanel.Reset();
                PlayerDeathWatcher.Reset();
                BossHandler.LookForBoss(sceneName);
                MethodHelpers.VisualMaskHelper.OnSceneChange(sceneTo);
            }
        }

        private static void CachePantheonPrefab(ref GameObject prefab, string objectName)
        {
            if (prefab != null) return;

            GameObject source = GameObject.Find(objectName);
            if (source == null) return;

            prefab = Object.Instantiate(source);
            prefab.transform.SetParent(null);
            prefab.SetActive(false);
            Object.DontDestroyOnLoad(prefab);
        }

        private string OnLevelUnload(string toScene)
        {
            _unloadTime = Time.realtimeSinceStartup;

            return toScene;
        }

        public static string GetSceneName()
        {
            if (GM == null)
            {
                instance.LogWarn("GameManager reference is null in GetSceneName");
                return "";
            }

            string sceneName = GM.GetSceneNameString();
            return sceneName;
        }

        public static float GetLoadTime()
        {
            return (float)Math.Round(_loadTime - _unloadTime, 2);
        }

        public static void Teleport(string scenename, Vector3 pos)
        {
            HC.transform.position = pos;

            HC.EnterWithoutInput(false);
            HC.proxyFSM.SendEvent("HeroCtrl-LeavingScene");
            HC.transform.SetParent(null);

            GM.NoLongerFirstGame();
            GM.SaveLevelState();
            GM.SetState(GameState.EXITING_LEVEL);
            GM.entryGateName = "dreamGate";
            RefCamera.FreezeInPlace();

            HC.ResetState();

            GM.LoadScene(scenename);
        }

        /// <summary>
        /// Add all public static methods on a type to the keybinds list. Methods must be decorated with the BindableMethod attribute.
        /// </summary>
        [PublicAPI]
        public static void AddToKeyBindList(Type BindableFunctionsClass)
        {
            foreach (MethodInfo method in BindableFunctionsClass.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (method.GetCustomAttribute<BindableMethod>(false) is BindableMethod attr)
                {
                    string name = attr.name;
                    string cat = attr.category;
                    bool allowLock = attr.allowLock;

                    instance.Log($"Recieved Action: {name} (from {BindableFunctionsClass.Name})");
                    AdditionalBindMethods.Add(name, (cat, allowLock, (Action)Delegate.CreateDelegate(typeof(Action), method)));
                } 
            }
        }

        /// <summary>
        /// Add an action to the keybinds list.
        /// </summary>
        [PublicAPI]
        public static void AddActionToKeyBindList(Action method, string name, string category)
        {
            AddActionToKeyBindList(method, name, category, true);   
        }

        /// <summary>
        /// Add an action to the keybinds list.
        /// </summary>
        [PublicAPI]
        public static void AddActionToKeyBindList(Action method, string name, string category, bool allowLock)
        {
            instance.Log($"Received Action: {name}");
            AdditionalBindMethods.Add(name, (category, allowLock, method));
        }

        internal static void SetUiLanguage(UiLanguageMode mode)
        {
            if (settings.UiLanguage == mode) return;
            settings.UiLanguage = mode;
            instance?.SaveSettings();
            GUIController.Instance?.RebuildMenus();
        }

        public void Log(object message) => Logger.LogInfo(message);

        public void LogDebug(object message) => Logger.LogDebug(message);

        public void LogWarn(object message) => Logger.LogWarning(message);

        public void LogError(object message) => Logger.LogError(message);

        private void OnDestroy()
        {
            if (!_initialized) return;

            SaveSettings();
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged -= LevelActivated;
            ModHooks.AfterSavegameLoadHook -= LoadCharacter;
            ModHooks.NewGameHook -= NewCharacter;
            ModHooks.BeforeSceneLoadHook -= OnLevelUnload;
            ModHooks.TakeHealthHook -= PlayerDamaged;
            ModHooks.FinishedLoadingModsHook -= InitializeUi;
            SceneWatcher.Dispose();
            GUIController.ReleaseInstance(_uiController);
            _uiController?.DestroyMenus();
            if (_uiObject != null) Object.Destroy(_uiObject);
            _harmony?.UnpatchSelf();
            _uiController = null;
            _uiObject = null;
            _uiInitialized = false;
            _initialized = false;
        }
    }


}
