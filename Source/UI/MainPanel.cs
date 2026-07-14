using System;
using System.Collections.Generic;
using System.Linq;
using DebugMod.Helpers;
using DebugMod.UI.Canvas;
using UnityEngine;

namespace DebugMod.UI
{
    public sealed class MainPanel : CanvasPanel
    {
        public const string GameplayTab = "Gameplay";
        public const string ItemsTab = "Items";
        public const string KeybindsTab = "Keybinds";

        private static readonly string[] GameplayCategories =
        {
            "Cheats", "Mod UI", "GamePlay Altering", "Visual", "Enemy Panel", "Bosses", "Dreamgate", "Misc"
        };

        private static readonly string[] ItemCategories =
        {
            "Skills", "Spells", "Charms", "Items", "Consumables", "Mask & Vessels"
        };

        private static readonly string[] KeybindCategoryOrder =
        {
            "Cheats", "Savestates", "Mod UI", "GamePlay Altering", "Enemy Panel", "Bosses", "Dreamgate",
            "Skills", "Spells", "Charms", "Items", "Consumables", "Mask & Vessels", "Visual", "Misc"
        };

        private static readonly Dictionary<string, string> ActionIcons = new Dictionary<string, string>
        {
            ["Increment Dash"] = "MothwingCloak",
            ["Give Mantis Claw"] = "MantisClaw",
            ["Give Monarch Wings"] = "MonarchWings",
            ["Give Crystal Heart"] = "CrystalHeart",
            ["Give Isma's Tear"] = "IsmasTear",
            ["Give Dream Nail"] = "DreamNail1",
            ["Give Dream Gate"] = "DreamGate",
            ["Give Great Slash"] = "NailArt_GreatSlash",
            ["Give Dash Slash"] = "NailArt_DashSlash",
            ["Give Cyclone Slash"] = "NailArt_CycloneSlash",
            ["Give Pale Ore"] = "PaleOre",
            ["Give Simple Keys"] = "SimpleKey",
            ["Give Rancid Eggs"] = "RancidEgg",
            ["Give Geo"] = "Geo",
            ["Give Essence"] = "Essence",
            ["Give Lantern"] = "Lantern",
            ["Give Tram Pass"] = "TramPass",
            ["Give Map & Quill"] = "MapQuill",
            ["Give City Crest"] = "CityKey",
            ["Give Shopkeeper's Key"] = "SlyKey",
            ["Give Elegant Key"] = "ElegantKey",
            ["Give Love Key"] = "LoveKey",
            ["Give Kingsbrand"] = "Kingsbrand",
            ["Give Delicate Flower"] = "Flower",
            ["Open All Stags"] = "LastStagFace",
            ["Give Mask"] = "Mask",
            ["Give Vessel"] = "Vessel"
        };

        private static readonly HashSet<Type> UnsupportedExtensionTypes = new HashSet<Type>();

        private const int TabHeightBase = 22;
        private const int HeaderHeightBase = 30;
        private const int TileHeightBase = 112;
        private static int TileColumns => Screen.width < 1600 ? 4 : 5;

        public static MainPanel Instance { get; private set; }

        private readonly Dictionary<string, CanvasPanel> _tabs = new Dictionary<string, CanvasPanel>();
        private readonly Dictionary<string, CanvasButton> _tabButtons = new Dictionary<string, CanvasButton>();
        private PanelBuilder _currentBuilder;

        public static void BuildPanel()
        {
            Instance = new MainPanel();
            Instance.Build();
        }

        private MainPanel() : base(nameof(MainPanel))
        {
            LocalPosition = new Vector2(Screen.width - UICommon.ScreenMargin - UICommon.RightSideWidth, UICommon.ScreenMargin);
            Size = new Vector2(UICommon.RightSideWidth, UICommon.MainPanelHeight);

            BuildGameplayTab();
            BuildItemsTab();
            BuildKeybindsTab();
            FinishCurrentTab();
            BuildTabButtons();
            SelectTab(DebugMod.settings.MainPanelCurrentTab);
        }

        public void SelectTab(string tabId)
        {
            if (!_tabs.ContainsKey(tabId)) tabId = GameplayTab;
            DebugMod.settings.MainPanelCurrentTab = tabId;

            foreach (KeyValuePair<string, CanvasPanel> tab in _tabs)
            {
                tab.Value.ActiveSelf = tab.Key == tabId;
            }

            foreach (KeyValuePair<string, CanvasButton> button in _tabButtons)
            {
                button.Value.Toggled = button.Key == tabId;
            }
        }

        public void OpenOrToggle(string tabId)
        {
            bool close = DebugMod.settings.TopMenuVisible && DebugMod.settings.MainPanelCurrentTab == tabId;
            DebugMod.settings.TopMenuVisible = !close;
            if (!close) SelectTab(tabId);
        }

        private void BuildGameplayTab()
        {
            BeginTab(GameplayTab);

            foreach (string category in GameplayCategories)
            {
                List<ActionEntry> actions = GetActions(category);
                if (actions.Count == 0 && category != "Mod UI") continue;
                AppendSection(category);
                if (category == "Mod UI") AppendLanguageControl();
                AppendActionGrid(actions);
            }

            AppendLegacyExtensions();
        }

        private void BuildItemsTab()
        {
            BeginTab(ItemsTab);

            foreach (string category in ItemCategories)
            {
                List<ActionEntry> actions = GetActions(category);
                if (actions.Count == 0) continue;
                AppendSection(category);

                List<ActionEntry> tiled = actions.Where(action => ActionIcons.ContainsKey(action.Name)).ToList();
                for (int index = 0; index < tiled.Count; index += TileColumns)
                {
                    AppendTileRow(tiled.Skip(index).Take(TileColumns).ToList());
                }

                AppendActionGrid(actions.Where(action => !ActionIcons.ContainsKey(action.Name)).ToList());
            }
        }

        private void BuildKeybindsTab()
        {
            BeginTab(KeybindsTab);
            List<ActionEntry> allActions = GetAllActions();
            IEnumerable<string> categories = KeybindCategoryOrder.Concat(allActions.Select(action => action.Category)).Distinct();

            foreach (string category in categories)
            {
                List<ActionEntry> actions = allActions.Where(action => action.Category == category).OrderBy(action => action.Name).ToList();
                if (actions.Count == 0) continue;
                AppendSection(category);
                foreach (ActionEntry action in actions) AppendKeybindRow(action);
            }
        }

        private void BeginTab(string id)
        {
            FinishCurrentTab();

            int tabHeight = UICommon.ScaleHeight(TabHeightBase);
            CanvasPanel tab = Add(new CanvasPanel(id));
            tab.LocalPosition = new Vector2(0, tabHeight - UICommon.BORDER_THICKNESS);
            tab.Size = new Vector2(Size.x, Size.y - tab.LocalPosition.y);
            tab.CollapseMode = CollapseMode.Deny;
            UICommon.AddBackground(tab);
            _tabs[id] = tab;

            CanvasScrollView scroll = tab.Add(new CanvasScrollView("ScrollView"));
            scroll.LocalPosition = new Vector2(tab.ContentMargin(), tab.ContentMargin());
            float scrollbarWidth = Math.Max(7, UICommon.ScaleWidth(11));
            scroll.Size = new Vector2(tab.Size.x - tab.ContentMargin() * 2 - UICommon.Margin - scrollbarWidth,
                tab.Size.y - tab.ContentMargin() * 2);

            CanvasScrollbar scrollbar = tab.Add(new CanvasScrollbar("Scrollbar"));
            scrollbar.LocalPosition = new Vector2(tab.ContentMargin() + scroll.Size.x, tab.ContentMargin(UICommon.Margin));
            scrollbar.Size = new Vector2(scrollbarWidth, tab.Size.y - tab.ContentMargin(UICommon.Margin) * 2);
            scrollbar.ScrollView = scroll;

            CanvasPanel content = scroll.SetContent(new CanvasPanel("Content"));
            content.Size = scroll.Size;
            _currentBuilder = new PanelBuilder(content)
            {
                DynamicLength = true,
                Padding = UICommon.Margin
            };
        }

        private void FinishCurrentTab()
        {
            if (_currentBuilder == null) return;
            _currentBuilder.Build();
            _currentBuilder = null;
        }

        private void BuildTabButtons()
        {
            string[] ids = { GameplayTab, ItemsTab, KeybindsTab };
            string[] labels = { "TAB_GAMEPLAY", "TAB_ITEMS", "TAB_KEYBINDS" };
            float width = (Size.x + UICommon.BORDER_THICKNESS) / ids.Length;
            float height = UICommon.ScaleHeight(TabHeightBase);

            for (int index = 0; index < ids.Length; index++)
            {
                string id = ids[index];
                CanvasButton button = Add(new CanvasButton(id + "Tab"));
                button.LocalPosition = new Vector2(index * (width - UICommon.BORDER_THICKNESS), 0);
                button.Size = new Vector2(width, height);
                button.Text.Text = Localization.Get(labels[index]);
                button.OnClicked += () => SelectTab(id);
                _tabButtons[id] = button;
            }
        }

        private void AppendSection(string key)
        {
            _currentBuilder.AppendPadding(UICommon.ScaleHeight(10));
            CanvasText header = _currentBuilder.AppendFixed(new CanvasText("Header" + _currentBuilder.GetCurrentLength()), UICommon.ScaleHeight(HeaderHeightBase));
            header.Text = Localization.Get(key);
            header.Font = UICommon.trajanBold;
            header.FontSize = Math.Max(UICommon.FontSize + 4, UICommon.ScaleHeight(22));
            header.Alignment = TextAnchor.MiddleCenter;
        }

        private void AppendLanguageControl()
        {
            CanvasPanel panel = _currentBuilder.AppendFixed(new CanvasPanel("LanguageControl"), UICommon.ControlHeight);
            using PanelBuilder row = new PanelBuilder(panel);
            row.Horizontal = true;
            row.InnerPadding = UICommon.Margin;

            CanvasText label = row.AppendFixed(new CanvasText("Label"), UICommon.ScaleWidth(90));
            label.Text = Localization.Get("UI_LANGUAGE");
            label.Alignment = TextAnchor.MiddleLeft;

            AppendLanguageButton(row, UiLanguageMode.English, "LANGUAGE_ENGLISH");
            AppendLanguageButton(row, UiLanguageMode.SimplifiedChinese, "LANGUAGE_CHINESE");
            AppendLanguageButton(row, UiLanguageMode.FollowGame, "LANGUAGE_FOLLOW_GAME");
        }

        private static void AppendLanguageButton(PanelBuilder row, UiLanguageMode mode, string key)
        {
            CanvasButton button = row.AppendFlex(new CanvasButton(mode.ToString()));
            button.Text.Text = Localization.Get(key);
            button.OnUpdate += () => button.Toggled = DebugMod.settings.UiLanguage == mode;
            button.OnClicked += () => DebugMod.SetUiLanguage(mode);
        }

        private void AppendActionGrid(IReadOnlyList<ActionEntry> actions)
        {
            const int columns = 2;
            for (int index = 0; index < actions.Count; index += columns)
            {
                CanvasPanel rowPanel = _currentBuilder.AppendFixed(
                    new CanvasPanel("ActionRow" + _currentBuilder.GetCurrentLength()), UICommon.ControlHeight);
                using PanelBuilder row = new PanelBuilder(rowPanel);
                row.Horizontal = true;
                row.InnerPadding = UICommon.Margin;
                float cellWidth = (rowPanel.Size.x - UICommon.Margin) / columns;

                for (int column = 0; column < columns; column++)
                {
                    int actionIndex = index + column;
                    if (actionIndex >= actions.Count)
                    {
                        row.AppendPadding(cellWidth);
                        continue;
                    }

                    ActionEntry action = actions[actionIndex];
                    CanvasPanel cell = row.AppendFixed(new CanvasPanel("Action" + action.Name), cellWidth);
                    BuildActionControl(cell, action);
                }
            }
        }

        private void AppendLegacyExtensions()
        {
            foreach (KeyValuePair<string, List<TopMenuButton>> menu in DebugMod.AdditionalTopMenuContent)
            {
                AppendSection(menu.Key);
                for (int index = 0; index < menu.Value.Count; index += 2)
                {
                    CanvasPanel rowPanel = _currentBuilder.AppendFixed(
                        new CanvasPanel("ExtensionRow" + _currentBuilder.GetCurrentLength()), UICommon.ControlHeight);
                    using PanelBuilder row = new PanelBuilder(rowPanel);
                    row.Horizontal = true;
                    row.InnerPadding = UICommon.Margin;
                    float cellWidth = (rowPanel.Size.x - UICommon.Margin) / 2f;

                    for (int column = 0; column < 2; column++)
                    {
                        int buttonIndex = index + column;
                        if (buttonIndex >= menu.Value.Count)
                        {
                            row.AppendPadding(cellWidth);
                            continue;
                        }

                        TopMenuButton extension = menu.Value[buttonIndex];
                        CanvasButton button = row.AppendFixed(new CanvasButton("Extension" + buttonIndex), cellWidth);
                        if (extension is TextButton textButton)
                        {
                            button.Text.Text = textButton.ButtonText;
                            button.OnClicked += () => textButton.ClickedFunction?.Invoke(textButton.ButtonText);
                        }
                        else if (extension is ImageButton imageButton && imageButton.ButtonImage != null)
                        {
                            button.RemoveText();
                            button.SetImage(imageButton.ButtonImage);
                            button.OnClicked += () => imageButton.ClickedFunction?.Invoke(imageButton.ButtonImage.name);
                        }
                        else
                        {
                            button.ActiveSelf = false;
                            Type type = extension?.GetType();
                            if (type != null && UnsupportedExtensionTypes.Add(type))
                            {
                                DebugMod.instance?.LogWarn("Unsupported TopMenuButton type: " + type.FullName);
                            }
                        }
                    }
                }
            }
        }

        private static void BuildActionControl(CanvasPanel panel, ActionEntry action)
        {
            using PanelBuilder control = new PanelBuilder(panel);
            control.Horizontal = true;

            CanvasButton button = control.AppendFlex(new CanvasButton("Button"));
            button.Text.Text = Localization.Get(action.Name);
            button.OnClicked += () => RunAction(action);
            button.OnUpdate += () =>
            {
                if (TryGetToggleState(action.Name, out bool state)) button.Toggled = state;
            };

            CanvasButton keybind = control.AppendSquare(new CanvasButton("Keybind"));
            keybind.RemoveText();
            keybind.OnClicked += () => BeginRebind(action.Name);
            keybind.OnUpdate += () =>
            {
                bool bound = DebugMod.settings.binds.TryGetValue(action.Name, out KeyCode key) && key != KeyCode.None;
                string icon = bound ? "IconDot" : "IconDotOutline";
                if (UICommon.images.TryGetValue(icon, out Texture2D texture)) keybind.SetImage(texture);
            };
        }

        private void AppendKeybindRow(ActionEntry action)
        {
            CanvasPanel panel = _currentBuilder.AppendFixed(new CanvasPanel("Bind" + action.Name), UICommon.ControlHeight);
            using PanelBuilder row = new PanelBuilder(panel);
            row.Horizontal = true;
            row.InnerPadding = UICommon.Margin;

            CanvasText name = row.AppendFlex(new CanvasText("Name"));
            name.Text = Localization.Get(action.Name);
            name.Alignment = TextAnchor.MiddleLeft;

            CanvasText key = row.AppendFixed(new CanvasText("Key"), UICommon.ScaleWidth(95));
            key.Alignment = TextAnchor.MiddleLeft;
            key.OnUpdate += () => key.Text = GetKeyText(action.Name);

            row.AppendSquare(CreateIconButton("Edit", "IconDotCircled", () => BeginRebind(action.Name)));
            row.AppendSquare(CreateIconButton("Clear", "IconX", () => ClearBind(action.Name)));
            row.AppendSquare(CreateIconButton("Run", "IconRun", () => RunAction(action)));
        }

        private void AppendTileRow(List<ActionEntry> actions)
        {
            CanvasPanel panel = _currentBuilder.AppendFixed(new CanvasPanel("TileRow" + _currentBuilder.GetCurrentLength()), UICommon.ScaleHeight(TileHeightBase));
            using PanelBuilder row = new PanelBuilder(panel);
            row.Horizontal = true;
            row.InnerPadding = UICommon.Margin;
            float tileWidth = (panel.Size.x - UICommon.Margin * (TileColumns - 1)) / TileColumns;

            foreach (ActionEntry action in actions)
            {
                CanvasPanel tile = row.AppendFixed(new CanvasPanel(action.Name), tileWidth);
                tile.CollapseMode = CollapseMode.Deny;

                CanvasButton button = tile.Add(new CanvasButton("Button"));
                button.Size = tile.Size;
                button.RemoveText();
                button.OnClicked += () => RunAction(action);
                button.OnUpdate += () =>
                {
                    if (TryGetToggleState(action.Name, out bool state)) button.Toggled = state;
                };

                int labelHeight = Math.Max(22, UICommon.ScaleHeight(32));
                CanvasImage icon = tile.Add(new CanvasImage("Icon"));
                icon.LocalPosition = new Vector2(UICommon.Margin, UICommon.Margin);
                icon.Size = new Vector2(tile.Size.x - UICommon.Margin * 2, tile.Size.y - labelHeight - UICommon.Margin * 2);
                if (UICommon.images.TryGetValue(ActionIcons[action.Name], out Texture2D texture)) icon.SetImage(texture);

                CanvasText label = tile.Add(new CanvasText("Label"));
                label.LocalPosition = new Vector2(UICommon.Margin, tile.Size.y - labelHeight);
                label.Size = new Vector2(tile.Size.x - UICommon.Margin * 2, labelHeight);
                label.Text = Localization.Get(action.Name);
                label.FontSize = Math.Max(9, UICommon.FontSize - 1);
                label.Alignment = TextAnchor.MiddleCenter;
            }

            for (int index = actions.Count; index < TileColumns; index++) row.AppendPadding(tileWidth);
        }


        private static CanvasButton CreateIconButton(string name, string icon, Action action)
        {
            CanvasButton button = new CanvasButton(name);
            button.RemoveText();
            if (UICommon.images.TryGetValue(icon, out Texture2D texture)) button.SetImage(texture);
            button.OnClicked += action;
            return button;
        }

        private static void BeginRebind(string name)
        {
            foreach (string pending in DebugMod.settings.binds
                         .Where(pair => pair.Value == KeyCode.None && pair.Key != name)
                         .Select(pair => pair.Key)
                         .ToList())
            {
                DebugMod.settings.binds.Remove(pending);
            }

            DebugMod.settings.binds[name] = KeyCode.None;
            GUIController.keyWarning = KeyCode.None;
        }

        private static void ClearBind(string name)
        {
            DebugMod.settings.binds.Remove(name);
            GUIController.keyWarning = KeyCode.None;
        }

        private static string GetKeyText(string name)
        {
            if (!DebugMod.settings.binds.TryGetValue(name, out KeyCode key)) return Localization.Get("KEYBIND_UNBOUND");
            return key == KeyCode.None ? Localization.Get("KEYBIND_WAITING") : key.ToString();
        }

        private static List<ActionEntry> GetAllActions()
        {
            Dictionary<string, ActionEntry> actions = new Dictionary<string, ActionEntry>();
            foreach (KeyValuePair<string, (string category, bool allowLock, Action method)> pair in DebugMod.bindMethods)
            {
                actions[pair.Key] = new ActionEntry(pair.Key, pair.Value.category, pair.Value.allowLock, pair.Value.method);
            }

            foreach (KeyValuePair<string, (string category, bool allowLock, Action method)> pair in DebugMod.AdditionalBindMethods)
            {
                actions[pair.Key] = new ActionEntry(pair.Key, pair.Value.category, pair.Value.allowLock, pair.Value.method);
            }

            return actions.Values.ToList();
        }

        private static List<ActionEntry> GetActions(string category) => GetAllActions()
            .Where(action => action.Category == category)
            .OrderBy(action => action.Name)
            .ToList();

        private static ActionEntry GetAction(string name) => GetAllActions().FirstOrDefault(action => action.Name == name);

        private static void RunAction(ActionEntry action)
        {
            if (action == null) return;
            try
            {
                if (!DebugMod.KeyBindLock || !action.AllowLock) action.Method();
            }
            catch (Exception exception)
            {
                DebugMod.instance?.LogError($"Error running {action.Name}: {exception}");
            }
        }

        private static bool TryGetToggleState(string name, out bool state)
        {
            state = false;
            try
            {
                switch (name)
                {
                    case "Infinite Jump": state = PlayerData.instance.infiniteAirJump; return true;
                    case "Infinite Soul": state = DebugMod.infiniteSoul; return true;
                    case "Infinite HP": state = DebugMod.infiniteHP; return true;
                    case "Invincibility": state = DebugMod.playerInvincible; return true;
                    case "Noclip": state = DebugMod.noclip; return true;
                    case "Lock KeyBinds": state = DebugMod.KeyBindLock; return true;
                    case "Freeze Game": state = DebugMod.PauseGameNoUIActive; return true;
                    case "Force Camera Follow": state = DebugMod.cameraFollow; return true;
                    case "Show Hitboxes": state = DebugMod.settings.ShowHitBoxes != 0; return true;
                    case "Toggle Cursor": state = DebugMod.settings.ShowCursorWhileUnpaused; return true;
                    case "Toggle HP Bars": state = EnemiesPanel.hpBars; return true;
                    case "Toggle Enemy Scan": state = EnemiesPanel.autoUpdate; return true;
                    case "Load Savestate On Death": state = DebugMod.stateOnDeath; return true;
                    case "Override Lockout": state = DebugMod.overrideLoadLockout; return true;
                    case "Toggle Info": state = DebugMod.settings.InfoPanelVisible; return true;
                    case "Toggle Top Menu": state = DebugMod.settings.TopMenuVisible; return true;
                    case "Toggle Console": state = DebugMod.settings.ConsoleVisible; return true;
                    case "Toggle Enemy Panel": state = DebugMod.settings.EnemiesPanelVisible; return true;
                    case "Increment Dash": state = PlayerData.instance.hasDash || PlayerData.instance.hasShadowDash; return true;
                    case "Give Mantis Claw": state = PlayerData.instance.hasWalljump; return true;
                    case "Give Monarch Wings": state = PlayerData.instance.hasDoubleJump; return true;
                    case "Give Crystal Heart": state = PlayerData.instance.hasSuperDash; return true;
                    case "Give Isma's Tear": state = PlayerData.instance.hasAcidArmour; return true;
                    case "Give Dream Nail": state = PlayerData.instance.hasDreamNail || PlayerData.instance.dreamNailUpgraded; return true;
                    case "Give Dream Gate": state = PlayerData.instance.hasDreamGate; return true;
                    case "Give Lantern": state = PlayerData.instance.hasLantern; return true;
                    case "Give Tram Pass": state = PlayerData.instance.hasTramPass; return true;
                    case "Give Map & Quill": state = PlayerData.instance.hasQuill; return true;
                    case "Give City Crest": state = PlayerData.instance.hasCityKey; return true;
                    case "Give Shopkeeper's Key": state = PlayerData.instance.hasSlykey; return true;
                    case "Give Elegant Key": state = PlayerData.instance.hasWhiteKey; return true;
                    case "Give Love Key": state = PlayerData.instance.hasLoveKey; return true;
                    case "Give Kingsbrand": state = PlayerData.instance.hasKingsBrand; return true;
                    case "Give Delicate Flower": state = PlayerData.instance.hasXunFlower && !PlayerData.instance.xunFlowerBroken; return true;
                    case "Overcharm": state = PlayerData.instance.overcharmed; return true;
                    default: return false;
                }
            }
            catch
            {
                return false;
            }
        }

        private sealed class ActionEntry
        {
            public string Name { get; }
            public string Category { get; }
            public bool AllowLock { get; }
            public Action Method { get; }

            public ActionEntry(string name, string category, bool allowLock, Action method)
            {
                Name = name;
                Category = category;
                AllowLock = allowLock;
                Method = method;
            }
        }
    }
}
