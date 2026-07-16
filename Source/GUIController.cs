using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using DebugMod.Hitbox;
using DebugMod.Helpers;
using DebugMod.UI;
using DebugMod.UI.Canvas;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DebugMod
{
    public class GUIController : MonoBehaviour
    {
        public Font trajanBold;
        public Font trajanNormal;
        public Font arial;
        public Dictionary<string, Texture2D> images = new Dictionary<string, Texture2D>();
        public Vector3 hazardLocation;
        public string respawnSceneWatch;
        public static bool didInput, inputEsc;
        public static KeyCode keyWarning = KeyCode.None;
        private static readonly HitboxViewer hitboxes = new();

        public GameObject canvas;
        private static GUIController _instance;
        private int _screenWidth;
        private int _screenHeight;
        private float? _resizeDetectedAt;
        private bool _manualRebuild;
        private bool _usingChinese;
        private bool _buildingMenus;
        internal static bool AllUiSuppressed { get; set; }

        internal static void ReleaseInstance(GUIController controller)
        {
            if (_instance == controller) _instance = null;
        }

        internal static void RequestMenuRebuild()
        {
            _instance?.RebuildMenus();
        }

        internal static void Shutdown()
        {
            CanvasTextField.UnloadHook();
            InfoPanel.Shutdown();
            GUIController controller = _instance;
            _instance = null;
            if (controller == null)
            {
                CanvasNode.DestroyAll();
                return;
            }

            controller.DestroyMenus();
            UnityEngine.Object.Destroy(controller.gameObject);
        }

        private readonly Array allKeyCodes = Enum.GetValues(typeof(KeyCode));

        private readonly List<KeyCode> UnbindableKeys = new List<KeyCode>()
        {
            KeyCode.Mouse0
        };

        /// <summary>
        /// If this returns true, all DebugMod UI elements will be hidden.
        /// </summary>
        public static bool ForceHideUI()
        {
            return DebugMod.GM.IsNonGameplayScene()
                && !DebugMod.GM.IsCinematicScene(); // Show UI in cutscenes
        }

        internal static bool HidePanels()
        {
            return ForceHideUI() || AllUiSuppressed;
        }

        public void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            AllUiSuppressed = DebugMod.settings.AllUiSuppressed;
            hazardLocation = PlayerData.instance.hazardRespawnLocation;
            respawnSceneWatch = PlayerData.instance.respawnScene;
        }

        public void BuildMenus()
        {
            if (_buildingMenus) return;
            _buildingMenus = true;

            try
            {
                EnemiesPanel.Reset();
                CanvasNode.DestroyAll();
                if (canvas != null)
                {
                    canvas.SetActive(false);
                    Destroy(canvas);
                }

                UICommon.LoadResources();
                trajanBold = UICommon.trajanBold;
                trajanNormal = UICommon.trajanNormal;
                arial = UICommon.arial;
                images = UICommon.images;

                canvas = new GameObject("DebugModCanvas");
                canvas.SetActive(false);
                UnityEngine.Canvas uiCanvas = canvas.AddComponent<UnityEngine.Canvas>();
                uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                uiCanvas.pixelPerfect = true;
                uiCanvas.sortingOrder = short.MaxValue;
                canvas.AddComponent<GraphicRaycaster>();

                RectTransform rect = canvas.GetComponent<RectTransform>();
                rect.anchorMin = rect.anchorMax = Vector2.zero;
                rect.pivot = Vector2.zero;
                rect.sizeDelta = new Vector2(Screen.width, Screen.height);

                DontDestroyOnLoad(canvas);

                MainPanel.BuildPanel();
                SaveStatesPanel.BuildPanel();
                EnemiesPanel.BuildMenu(canvas);
                Console.BuildMenu(canvas);
                InfoPanel.BuildInfoPanels(canvas);
                CanvasButton.BuildHoverBorder();
                ConfirmDialog.BuildPanel();

                _screenWidth = Screen.width;
                _screenHeight = Screen.height;
                _usingChinese = Localization.IsSimplifiedChinese;
                _resizeDetectedAt = null;
                _manualRebuild = false;
                canvas.SetActive(false);

                if (DebugMod.settings.EnemiesPanelVisible || EnemiesPanel.hpBars || EnemiesPanel.hitboxes)
                    EnemiesPanel.RefreshEnemyList();
                DebugMod.instance.LogDebug($"UI built for {Screen.width}x{Screen.height}");
            }
            catch (Exception exception)
            {
                DebugMod.instance.LogError("Error building UI: " + exception);
            }
            finally
            {
                _buildingMenus = false;
            }
        }

        internal void RebuildMenus()
        {
            _manualRebuild = true;
        }

        internal void DestroyMenus()
        {
            hitboxes.Unload();
            EnemiesPanel.Reset();
            CanvasNode.DestroyAll();
            if (canvas == null) return;
            canvas.SetActive(false);
            Destroy(canvas);
            canvas = null;
        }

        public void Update()
        {
            if (DebugMod.GM == null) return;

            if (_manualRebuild)
            {
                BuildMenus();
            }

            if (_screenWidth != Screen.width || _screenHeight != Screen.height)
            {
                _screenWidth = Screen.width;
                _screenHeight = Screen.height;
                _resizeDetectedAt = Time.realtimeSinceStartup;
            }

            if (_resizeDetectedAt.HasValue && Time.realtimeSinceStartup >= _resizeDetectedAt.Value + 0.1f)
            {
                BuildMenus();
            }

            bool usingChinese = Localization.IsSimplifiedChinese;
            if (usingChinese != _usingChinese)
            {
                BuildMenus();
            }

            if (canvas == null) return;

            EnemiesPanel.Update();
            Console.Update();
            InfoPanel.Update();

            bool hideCanvas = ForceHideUI();
            bool hidePanels = hideCanvas || AllUiSuppressed;
            canvas.SetActive(!hideCanvas);
            if (!hideCanvas)
            {
                if (MainPanel.Instance != null)
                    MainPanel.Instance.ActiveSelf = !hidePanels && DebugMod.settings.TopMenuVisible;
                if (SaveStatesPanel.Instance != null)
                    SaveStatesPanel.Instance.ActiveSelf = !hidePanels && SaveStatesPanel.ShouldBeVisible;

                for (int i = 0; i < CanvasNode.allNodes.Count;)
                {
                    CanvasNode node = CanvasNode.allNodes[i];
                    if (node.ActiveSelf)
                    {
                        node.Update();
                        i++;
                    }
                    else
                    {
                        i += node.childCount;
                    }
                }

                if (EventSystem.current != null)
                {
                    GameObject selected = EventSystem.current.currentSelectedGameObject;
                    if (selected != null && selected.GetComponent<global::DebugMod.MonoBehaviours.NodeRef>() != null &&
                        selected.GetComponent<InputField>() == null)
                    {
                        EventSystem.current.SetSelectedGameObject(null);
                    }
                }
            }

            if (DebugMod.GetSceneName() == "Menu_Title") return;

            // If the mouse is visible, then make sure it can be used.
            // Normally, allowMouseInput is false until first pause and then true from then on (even when not paused)
            bool visiblePanelNeedsMouse = !AllUiSuppressed &&
                                          (DebugMod.settings.TopMenuVisible ||
                                           DebugMod.settings.EnemiesPanelVisible ||
                                           SaveStatesPanel.ShouldBeVisible);
            bool debugMouseNeeded = DebugMod.settings.ShowCursorWhileUnpaused ||
                                    DebugMod.PauseGameNoUIActive ||
                                    visiblePanelNeedsMouse;
            if (debugMouseNeeded && !ForceHideUI())
            {
                BindableFunctions.SetAlwaysShowCursor();
                if (!UIManager.instance.inputModule.allowMouseInput) InputHandler.Instance.StartUIInput();
                UIManager.instance.inputModule.allowMouseInput = true;
                Cursor.visible = true;
            }
            else
            {
                BindableFunctions.UnsetAlwaysShowCursor();
            }

            //Handle keybinds
            //foreach (KeyValuePair<string, KeyCode> bind in DebugMod.settings.binds)
            if (!CanvasTextField.AnyFieldFocused)
            for(int i = 0; i < DebugMod.settings.binds.Count; i++)
            {
                var bind = DebugMod.settings.binds.ElementAt(i);
                string bindName = bind.Key;
                KeyCode bindKeyCode  = bind.Value;
                
                if (DebugMod.bindMethods.ContainsKey(bindName) || DebugMod.AdditionalBindMethods.ContainsKey(bindName))
                {
                    //check for keys that are waiting to be bound
                    if (bindKeyCode == KeyCode.None)
                    {
                        foreach (KeyCode kc in allKeyCodes)
                        {
                            if (Input.GetKeyDown(kc) && !UnbindableKeys.Contains(kc))
                            {
                                if (keyWarning != kc)
                                {
                                    foreach (KeyValuePair<string, KeyCode> kvp in DebugMod.settings.binds)
                                    {
                                        if (kvp.Value == kc)
                                        {
                                            Console.AddLine($"{Localization.Get("KEYBIND_CONFLICT")} " +
                                                            $"{kc}: {Localization.Get(kvp.Key)}. " +
                                                            Localization.Get("KEYBIND_PRESS_AGAIN"));
                                            keyWarning = kc;
                                        }
                                    }

                                    if (keyWarning == kc) break;
                                }

                                keyWarning = KeyCode.None;

                                //remove bind
                                if (kc == KeyCode.Escape)
                                {
                                    DebugMod.settings.binds.Remove(bindName);
                                    i--;
                                    DebugMod.instance.LogWarn($"The key {Enum.GetName(typeof(KeyCode),kc)} has been unbound from {bindName}");
                                }
                                else if (kc != KeyCode.Escape)
                                {
                                    DebugMod.settings.binds[bindName] = kc;
                                }

                                break;
                            }
                        }
                    }
                    else if (Input.GetKeyDown(bindKeyCode))
                    {
                        //This makes sure atleast you can close the UI when the KeyBindLock is active.
                        //Im sure theres a better way to do this but idk. 
                        try
                        {
                            //cat, allowLock, the method
                            BindableAction methodData;
                            
                            if (DebugMod.AdditionalBindMethods.TryGetValue(bindName, out methodData)
                                || DebugMod.bindMethods.TryGetValue(bindName, out methodData))
                            {
                                //run if not locked or locked but bind doesnt allow locks
                                if (!DebugMod.KeyBindLock || DebugMod.KeyBindLock && !methodData.allowLock)
                                {
                                    methodData.method.Invoke();
                                }
                            }

                        }
                        catch (Exception e)
                        {
                            DebugMod.instance.LogError("Error running keybind method " + bindName + ":\n" +
                                                       e.ToString());
                        }
                        
                    }
                }
            }
            
            if (SaveStateManager.inSelectSlotState)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    ConfirmDialog.Instance?.Hide();
                    SaveStateManager.CancelSlotSelection();
                }

                foreach (KeyValuePair<KeyCode, int> entry in DebugMod.alphaKeyDict)
                {
                    
                    if (Input.GetKeyDown(entry.Key))
                    {
                        if (DebugMod.alphaKeyDict.TryGetValue(entry.Key, out int keyInt))
                        {
                            // keyInt should be between 0-9
                            if (SaveStatesPanel.Instance != null) SaveStatesPanel.Instance.RequestSelectSaveSlot(keyInt);
                            else SaveStateManager.SelectSlotFromUi(keyInt);
                            break;
                        }
                    }
                }
            }

            if (DebugMod.infiniteSoul 
                && PlayerData.instance.MPCharge < PlayerData.instance.maxMP 
                && PlayerData.instance.health > 0 
                && HeroController.instance != null
                && !HeroController.instance.cState.dead
                && GameManager.instance.IsGameplayScene())
            {
                PlayerData.instance.MPCharge = PlayerData.instance.maxMP - 1;
                if (PlayerData.instance.MPReserveMax > 0)
                {
                    PlayerData.instance.MPReserve = PlayerData.instance.MPReserveMax - 1;
                    HeroController.instance.TakeReserveMP(1);
                    HeroController.instance.AddMPChargeSpa(2);
                }
                //HeroController.instance.TakeReserveMP(1);
                HeroController.instance.AddMPChargeSpa(1);
            }

            if (DebugMod.playerInvincible && PlayerData.instance != null)
            {
                PlayerData.instance.isInvincible = true;
            }

            if (DebugMod.noclip)
            {
                if (DebugMod.IH.inputActions.left.IsPressed)
                {
                    DebugMod.noclipPos = new Vector3(DebugMod.noclipPos.x - Time.deltaTime * 20f * DebugMod.settings.NoClipSpeedModifier, DebugMod.noclipPos.y, DebugMod.noclipPos.z);
                }

                if (DebugMod.IH.inputActions.right.IsPressed)
                {
                    DebugMod.noclipPos = new Vector3(DebugMod.noclipPos.x + Time.deltaTime * 20f * DebugMod.settings.NoClipSpeedModifier, DebugMod.noclipPos.y, DebugMod.noclipPos.z);
                }

                if (DebugMod.IH.inputActions.up.IsPressed)
                {
                    DebugMod.noclipPos = new Vector3(DebugMod.noclipPos.x, DebugMod.noclipPos.y + Time.deltaTime * 20f * DebugMod.settings.NoClipSpeedModifier, DebugMod.noclipPos.z);
                }

                if (DebugMod.IH.inputActions.down.IsPressed)
                {
                    DebugMod.noclipPos = new Vector3(DebugMod.noclipPos.x, DebugMod.noclipPos.y - Time.deltaTime * 20f * DebugMod.settings.NoClipSpeedModifier, DebugMod.noclipPos.z);
                }

                if (HeroController.instance.transitionState == GlobalEnums.HeroTransitionState.WAITING_TO_TRANSITION)
                {
                    DebugMod.RefKnight.transform.position = DebugMod.noclipPos;
                }
                else
                {
                    DebugMod.noclipPos = DebugMod.RefKnight.transform.position;
                }
            }

            if (DebugMod.cameraFollow)
            {
                BindableFunctions.cameraGameplayScene.SetValue(DebugMod.RefCamera, false);
                DebugMod.RefCamera.SnapTo(DebugMod.RefKnight.transform.position.x, DebugMod.RefKnight.transform.position.y);
            }

            if (PlayerData.instance.hazardRespawnLocation != hazardLocation)
            {
                hazardLocation = PlayerData.instance.hazardRespawnLocation;
                Console.AddLine("Hazard Respawn location updated: " + hazardLocation.ToString());

                if (DebugMod.settings.EnemiesPanelVisible)
                {
                    EnemiesPanel.EnemyUpdate(200f);
                }
            }
            if (!string.IsNullOrEmpty(respawnSceneWatch) && respawnSceneWatch != PlayerData.instance.respawnScene)
            {
                respawnSceneWatch = PlayerData.instance.respawnScene;
                Console.AddLine(string.Concat(new string[]
                {
                    "Save Respawn updated, new scene: ",
                    PlayerData.instance.respawnScene.ToString(),
                    ", Map Zone: ",
                    GameManager.instance.GetCurrentMapZone(),
                    ", Respawn Marker: ",
                    PlayerData.instance.respawnMarkerName.ToString()
                }));
            }
            int requestedHitboxState = DebugMod.settings.ShowHitBoxes;
            if (HitboxViewer.State != requestedHitboxState)
            {
                if (requestedHitboxState != 0)
                {
                    hitboxes.Load();
                }
                else if (HitboxViewer.State != 0)
                {
                    hitboxes.Unload();
                }
            }
        }

        public static GUIController Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = UnityEngine.Object.FindObjectOfType<GUIController>();
                    if (_instance == null)
                    {
                        DebugMod.instance.LogWarn("[DEBUG MOD] Couldn't find GUIController");

                        GameObject GUIObj = new GameObject();
                        _instance = GUIObj.AddComponent<GUIController>();
                        DontDestroyOnLoad(GUIObj);
                    }
                }
                return _instance;
            }
            set
            {
            }
        }
    }
}
