using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
//we now use ienumerator so this is required (lost my mind over this)
using System.Collections;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Modding;
using MonoMod.ModInterop;
using UnityEngine;
using UnityEngine.SceneManagement;
using GlobalEnums;
using JetBrains.Annotations;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace DebugMod
{
    internal struct BindableAction
    {
        internal readonly string category;
        internal readonly bool allowLock;
        internal readonly Action method;

        internal BindableAction(string category, bool allowLock, Action method)
        {
            this.category = category;
            this.allowLock = allowLock;
            this.method = method;
        }
    }

    public class DebugMod : Mod<SaveSettings, GlobalSettings>, ITogglableMod
    {
        public override string GetVersion()
        {
            Assembly asm = typeof(DebugMod).Assembly;
            string ver = asm.GetName().Version.ToString();

            using var sha1 = SHA1.Create();
            using FileStream stream = File.OpenRead(asm.Location);

            byte[] hashBytes = sha1.ComputeHash(stream);

            string hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();

            return $"{ver}-legacy-1.4.3.2-{hash.Substring(0, 6)}";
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
        
        private static GlobalSettings _settings = new GlobalSettings();

        public static GlobalSettings settings
        {
            get { return _settings; }
            set
            {
                _settings = value ?? new GlobalSettings();
                if (instance != null) instance.GlobalSettings = _settings;
            }
        }

        private static float _loadTime;
        private static float _unloadTime;
        private static bool _loadingChar;
        private static bool _initialized;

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

        internal static Dictionary<string, BindableAction> bindMethods = new Dictionary<string, BindableAction>();
        internal static Dictionary<string, BindableAction> AdditionalBindMethods = new Dictionary<string, BindableAction>();
        internal static readonly Dictionary<string, List<TopMenuButton>> AdditionalTopMenuContent = new();

        internal static Dictionary<KeyCode, int> alphaKeyDict = new Dictionary<KeyCode, int>();

        static int alphaStart;
        static int alphaEnd;
        
        public override void Initialize()
        {
            if (_initialized) return;
            try
            {
                InitializeRuntime();
                _initialized = true;
            }
            catch
            {
                CleanupRuntime();
                throw;
            }
        }

        private void InitializeRuntime()
        {
            settings = GlobalSettings;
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

                    bindMethods.Add(name, new BindableAction(cat, allowLock, (Action)Delegate.CreateDelegate(typeof(Action), method)));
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
            
            
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged += LevelActivated;
            GameObject UIObj = new GameObject();
            UIObj.AddComponent<GUIController>();
            Object.DontDestroyOnLoad(UIObj);
            
            saveStateManager = new SaveStateManager();
            ModHooks.Instance.AfterSavegameLoadHook += LoadCharacter;

            //ModHooks.Instance.HitInstanceHook += DoDamage;

            ModHooks.Instance.NewGameHook += NewCharacter;
            ModHooks.Instance.BeforeSceneLoadHook += OnLevelUnload;
            ModHooks.Instance.TakeHealthHook += PlayerDamaged;
            ModHooks.Instance.ApplicationQuitHook += PersistSettings;

            //hooks needed for savestate fixes
            On.HeroController.HazardRespawn += OnHazardRespawn;
            On.HeroController.Invulnerable += OnInvulnerable;

            if (settings.ShowCursorWhileUnpaused)
            {
                BindableFunctions.SetAlwaysShowCursor();
            }

            BossHandler.PopulateBossLists();
            GUIController.Instance.BuildMenus();
            PlayerDeathWatcher.Init();
            SceneWatcher.Init();

            KeyBindLock = false;
            TimeScaleActive = false;


            Console.AddLine("New session started " + DateTime.Now);
        }

        public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
        {
            if (preloadedObjects != null)
            {
                Panth1Prefab = preloadedObjects["GG_Atrium"]["GG_Challenge_Door (1)"];
                Panth2Prefab = preloadedObjects["GG_Atrium"]["GG_Challenge_Door (2)"];
                Panth3Prefab = preloadedObjects["GG_Atrium"]["GG_Challenge_Door (3)"];
                Panth4Prefab = preloadedObjects["GG_Atrium"]["GG_Challenge_Door (4)"];
                Panth5Prefab = preloadedObjects["GG_Atrium_Roof"]["GG_Final_Challenge_Door"];
                Object.DontDestroyOnLoad(Panth1Prefab);
                Object.DontDestroyOnLoad(Panth2Prefab);
                Object.DontDestroyOnLoad(Panth3Prefab);
                Object.DontDestroyOnLoad(Panth4Prefab);
                Object.DontDestroyOnLoad(Panth5Prefab);
            }
            base.Initialize(preloadedObjects);
        }

        public void Unload()
        {
            if (!_initialized) return;

            try
            {
                PersistSettings();
            }
            finally
            {
                try
                {
                    CleanupRuntime();
                }
                finally
                {
                    _initialized = false;
                }
            }
        }

        private void CleanupRuntime()
        {
            UnityEngine.SceneManagement.SceneManager.activeSceneChanged -= LevelActivated;
            ModHooks.Instance.AfterSavegameLoadHook -= LoadCharacter;
            ModHooks.Instance.NewGameHook -= NewCharacter;
            ModHooks.Instance.BeforeSceneLoadHook -= OnLevelUnload;
            ModHooks.Instance.TakeHealthHook -= PlayerDamaged;
            ModHooks.Instance.ApplicationQuitHook -= PersistSettings;
            On.HeroController.HazardRespawn -= OnHazardRespawn;
            On.HeroController.Invulnerable -= OnInvulnerable;
            On.SetVersionNumber.Start -= ChangeVersionNumber;
            On.MenuStyleTitle.SetTitle -= FixMenuTitle;

            BindableFunctions.UnsetAlwaysShowCursor();
            BindableFunctions.ClearSceneDataHook?.Invoke();
            BindableFunctions.ClearSceneDataHook = null;
            SceneWatcher.Unload();
            PlayerDeathWatcher.Unload();
            global::DebugMod.Hitbox.ShadeSpawnLocation.UnloadAll();
            GUIController.Shutdown();

            GameObject easterEgg = GameObject.Find("DebugEasterEgg");
            if (easterEgg != null) Object.Destroy(easterEgg);

            if (GameManager.instance != null)
            {
                MonoBehaviours.TimeScale timeScale = GameManager.instance.GetComponent<MonoBehaviours.TimeScale>();
                if (timeScale != null) Object.Destroy(timeScale);
                MonoBehaviours.FrameByFrameAdvance frameAdvance = GameManager.instance.GetComponent<MonoBehaviours.FrameByFrameAdvance>();
                if (frameAdvance != null) Object.Destroy(frameAdvance);
            }

            RestoreRuntimeStateForUnload();
            SaveStateManager.CancelSlotSelection();
            saveStateManager = null;
            CurrentHazardCoro = null;
            CurrentInvulnCoro = null;
            KeyBindLock = false;
            TimeScaleActive = false;
            PauseGameNoUIActive = false;
        }

        private static void RestoreRuntimeStateForUnload()
        {
            if (PauseGameNoUIActive)
            {
                if (GameCameras.instance != null) GameCameras.instance.ResumeCameraShake();
                if (GameManager.instance != null)
                {
                    GameManager.instance.isPaused = false;
                    if (GameManager.instance.ui != null) GameManager.instance.ui.SetState(UIState.PLAYING);
                    GameManager.instance.SetState(GameState.PLAYING);
                    if (GameManager.instance.inputHandler != null) GameManager.instance.inputHandler.AllowPause();
                }
                if (HeroController.instance != null) HeroController.instance.UnPause();
                Time.timeScale = 1f;
            }

            if (PlayerData.instance != null)
            {
                PlayerData.instance.infiniteAirJump = false;
                PlayerData.instance.isInvincible = false;
            }

            HeroController hero = HeroController.instance;
            if (hero != null)
            {
                Collider2D heroCollider = hero.GetComponent<Collider2D>();
                if (heroCollider != null) heroCollider.enabled = true;

                Transform heroBoxTransform = hero.transform.Find("HeroBox");
                if (heroBoxTransform != null)
                {
                    heroBoxTransform.gameObject.SetActive(true);
                    Collider2D heroBox = heroBoxTransform.GetComponent<Collider2D>();
                    if (heroBox != null) heroBox.enabled = true;
                }
            }

            if (cameraFollow && GameManager.instance != null && GameManager.instance.cameraCtrl != null &&
                BindableFunctions.cameraGameplayScene != null)
            {
                BindableFunctions.cameraGameplayScene.SetValue(GameManager.instance.cameraCtrl, true);
            }

            infiniteHP = false;
            infiniteSoul = false;
            playerInvincible = false;
            noclip = false;
            cameraFollow = false;
            PauseGameNoUIActive = false;
        }

        public DebugMod()
        {
            instance = this;
            // Register exports early so other mods can use them when initializing
            typeof(DebugExport).ModInterop();

            // idk
            DoTrollMenu();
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

            On.SetVersionNumber.Start += ChangeVersionNumber;
            On.MenuStyleTitle.SetTitle += FixMenuTitle;
        }

        private void FixMenuTitle(On.MenuStyleTitle.orig_SetTitle orig, MenuStyleTitle self, int index)
        {
            if (GameObject.Find("DebugEasterEgg") == null) orig(self, index);
            else if (OpenedSave) orig(self, index);

            else
            {
                Log("Running");
                MenuStyleTitle.TitleSpriteCollection spriteCollection =
                    index < 0 || index >= self.TitleSprites.Length
                        ? self.DefaultTitleSprite
                        : self.TitleSprites[index];

                Texture2D RealTitle_texture = new Texture2D(1, 1);
                using (Stream stream = Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("DebugMod.Images.SilkNever.png"))
                {
                    byte[] bytes = new byte[stream.Length];
                    stream.Read(bytes, 0, bytes.Length);
                    RealTitle_texture.LoadImage(bytes, false);
                    RealTitle_texture.name = "SilkNever";
                }

                var RealTitle = Sprite.Create(RealTitle_texture,
                    new Rect(0, 0, RealTitle_texture.width, RealTitle_texture.height),
                    new Vector2(0.5f, 0.5f), spriteCollection.Default.pixelsPerUnit, 0, SpriteMeshType.FullRect);

                self.Title.sprite = RealTitle;
            }
        }

        private void ChangeVersionNumber(On.SetVersionNumber.orig_Start orig, SetVersionNumber self)
        {
            Text textUi = ReflectionHelper.GetField<SetVersionNumber, Text>(self, "textUi");

            if (!(textUi != null)) return;
            
            string VersionNumber = OpenedSave ? Constants.GAME_VERSION : "1.2.2.1";
            StringBuilder stringBuilder = new StringBuilder(VersionNumber);
            textUi.text = stringBuilder.ToString();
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
            instance?.PersistSettings();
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

        private void PersistSettings()
        {
            SaveGlobalSettings();
            instance.Log("Saved");
        }

        //preloading required for pantheon savestates
        public override List<(string, string)> GetPreloadNames()
        {
            return new List<(string, string)>
            {
                ("GG_Atrium", "GG_Challenge_Door (1)"),
                ("GG_Atrium", "GG_Challenge_Door (2)"),
                ("GG_Atrium", "GG_Challenge_Door (3)"),
                ("GG_Atrium", "GG_Challenge_Door (4)"),
                ("GG_Atrium_Roof", "GG_Final_Challenge_Door"),
        };
        }

        private int PlayerDamaged(int damageAmount)
        {

            int damage = infiniteHP ? 0 : damageAmount;
            if (stateOnDeath &&
                PlayerData.instance.health - damage <= 0 &&
                saveStateManager.LoadSaveState(SaveStateType.Memory))
            {
                Console.AddLine("Lethal damage prevented, savestate loading");
                return 0;
            }
            return damage;
        }

        //save coros so they can be forcibly stopped
        public static IEnumerator OnHazardRespawn(On.HeroController.orig_HazardRespawn orig, HeroController self)
        {
            CurrentHazardCoro = orig(self);
            return CurrentHazardCoro;
        }

        public static IEnumerator OnInvulnerable(On.HeroController.orig_Invulnerable orig, HeroController self, float duration)
        {
            CurrentInvulnCoro = orig(self, duration);
            return CurrentInvulnCoro;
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
            
            if (_loadingChar)
            {
                TimeSpan timeSpan = TimeSpan.FromSeconds(PlayerData.instance.playTime);
                string text = string.Format("{0:00}.{1:00}", Math.Floor(timeSpan.TotalHours), timeSpan.Minutes);
                int profileID = PlayerData.instance.profileID;
                Console.AddLine("New savegame loaded. Profile playtime " + text + " Completion: " + PlayerData.instance.completionPercentage + " Save slot: " + profileID + " Game Version: " + PlayerData.instance.version);
                _loadingChar = false;
            }

            if (GM.IsGameplayScene())
            {
                _loadTime = Time.realtimeSinceStartup;
                Console.AddLine("New scene loaded: " + sceneName);
                EnemiesPanel.Reset();
                PlayerDeathWatcher.Reset();
                BossHandler.LookForBoss(sceneName);
                MethodHelpers.VisualMaskHelper.OnSceneChange(sceneTo);
            }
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
        /// Adds a menu to the top menu, with the provided name and button list.
        /// </summary>
        [PublicAPI]
        public static void AddTopMenuContent(string MenuName, List<TopMenuButton> ButtonList)
        {
            if (string.IsNullOrEmpty(MenuName) || MenuName.Trim().Length == 0) throw new ArgumentException("Menu name is required", nameof(MenuName));
            if (ButtonList == null) throw new ArgumentNullException(nameof(ButtonList));

            if (!AdditionalTopMenuContent.TryGetValue(MenuName, out List<TopMenuButton> buttons))
            {
                buttons = new List<TopMenuButton>();
                AdditionalTopMenuContent.Add(MenuName, buttons);
            }
            buttons.AddRange(ButtonList);
            GUIController.RequestMenuRebuild();
        }
        
        /// <summary>
        /// Add all public static methods on a type to the keybinds list. Methods must be decorated with the BindableMethod attribute.
        /// </summary>
        [PublicAPI]
        public static void AddToKeyBindList(Type BindableFunctionsClass)
        {
            bool added = false;
            foreach (MethodInfo method in BindableFunctionsClass.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                object[] attributes = method.GetCustomAttributes(typeof(BindableMethod), false);
                if (attributes.Length > 0)
                {
                    BindableMethod attr = (BindableMethod)attributes[0];
                    string name = attr.name;
                    string cat = attr.category;
                    bool allowLock = attr.allowLock;

                    instance.Log($"Recieved Action: {name} (from {BindableFunctionsClass.Name})");
                    AdditionalBindMethods.Add(name, new BindableAction(cat, allowLock, (Action)Delegate.CreateDelegate(typeof(Action), method)));
                    added = true;
                }
            }

            if (added) GUIController.RequestMenuRebuild();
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
            AdditionalBindMethods.Add(name, new BindableAction(category, allowLock, method));
            GUIController.RequestMenuRebuild();
        }

        internal static void SetUiLanguage(UiLanguageMode mode)
        {
            if (settings.UiLanguage == mode) return;
            settings.UiLanguage = mode;
            instance?.PersistSettings();
            GUIController.RequestMenuRebuild();
        }
    }


}
