using System;
using System.Collections.Generic;
using DebugMod.Helpers;
using DebugMod.UI.Canvas;
using UnityEngine;

namespace DebugMod.UI
{
    public sealed class SaveStatesPanel : CanvasPanel
    {
        private static int QuickButtonWidth => Mathf.Clamp(UICommon.ScaleWidth(75), 60, 90);
        private static int FileButtonWidth => Mathf.Clamp(UICommon.ScaleWidth(70), 58, 85);

        public static SaveStatesPanel Instance { get; private set; }
        public static bool ShouldBeVisible => DebugMod.settings.SaveStatePanelVisible || SaveStateManager.inSelectSlotState;
        public static bool ShouldBeExpanded => DebugMod.settings.SaveStatePanelExpanded || SaveStateManager.inSelectSlotState;

        private readonly Dictionary<int, string[]> _saveSlotInfo = new Dictionary<int, string[]>();
        private readonly Dictionary<int, CanvasButton> _readSlotButtons = new Dictionary<int, CanvasButton>();
        private readonly Dictionary<int, CanvasButton> _writeSlotButtons = new Dictionary<int, CanvasButton>();
        private float _lastSaveInfoUpdate;

        public static void BuildPanel()
        {
            Instance = new SaveStatesPanel();
            Instance.Build();
        }

        private SaveStatesPanel() : base(nameof(SaveStatesPanel))
        {
            LocalPosition = new Vector2(Screen.width / 2f - UICommon.SaveStatePanelWidth / 2f, UICommon.ScreenMargin);
            Size = new Vector2(UICommon.SaveStatePanelWidth, 0);
            ActiveSelf = ShouldBeVisible;
            OnUpdate += UpdateSaveSlotInfo;

            CanvasImage expandedBackground = UICommon.AddBackground(this);
            expandedBackground.ActiveSelf = ShouldBeExpanded;
            OnUpdate += () => expandedBackground.ActiveSelf = ShouldBeExpanded;

            CanvasPanel collapsed = Add(new CanvasPanel("Collapsed"));
            collapsed.Size = Size;
            collapsed.CollapseMode = CollapseMode.Deny;

            PanelBuilder builder = new PanelBuilder(collapsed)
            {
                DynamicLength = true,
                OuterPadding = collapsed.ContentMargin(UICommon.Margin),
                InnerPadding = UICommon.Margin
            };

            CanvasPanel quickslotPanel = builder.AppendFixed(new CanvasPanel("Quickslot"), UICommon.ControlHeight);
            using (PanelBuilder quickslot = new PanelBuilder(quickslotPanel))
            {
                quickslot.Horizontal = true;
                quickslot.InnerPadding = UICommon.Margin;

                CanvasText quickslotLabel = quickslot.AppendFlex(new CanvasText("Label"));
                quickslotLabel.Alignment = TextAnchor.MiddleLeft;
                quickslotLabel.OnUpdate += () =>
                {
                    SaveState state = SaveStateManager.quickState;
                    string value = state != null && state.IsSet()
                        ? state.GetSaveStateID()
                        : Localization.Get("SAVESTATE_SLOT_EMPTY");
                    quickslotLabel.Text = Localization.Get("SAVESTATE_QUICKSLOT") + ": " + value;
                };

                quickslot.AppendFixed(CreateButton("Load", "SAVESTATE_LOAD", BindableFunctions.LoadState), QuickButtonWidth);
                quickslot.AppendFixed(CreateButton("Save", "SAVESTATE_SAVE", BindableFunctions.SaveState), QuickButtonWidth);

                CanvasButton toggle = quickslot.AppendSquare(new CanvasButton("ToggleExpanded"));
                toggle.ImageOnly(GetImage("IconPlus"));
                toggle.OnUpdate += () => toggle.SetImage(GetImage(
                    ShouldBeExpanded ? "IconMinus" : "IconPlus"));
                toggle.OnClicked += ToggleExpanded;
            }

            builder.Build();
            CanvasImage collapsedBackground = UICommon.AddBackground(collapsed);
            collapsedBackground.ActiveSelf = !ShouldBeExpanded;
            OnUpdate += () => collapsedBackground.ActiveSelf = !ShouldBeExpanded;

            CanvasPanel expanded = Add(new CanvasPanel("Expanded"));
            expanded.Size = Size;
            expanded.CollapseMode = CollapseMode.Deny;
            expanded.ActiveSelf = ShouldBeExpanded;
            OnUpdate += () => expanded.ActiveSelf = ShouldBeExpanded;

            builder = new PanelBuilder(expanded)
            {
                DynamicLength = true,
                OuterPadding = expanded.ContentMargin(UICommon.Margin),
                InnerPadding = UICommon.Margin
            };

            builder.AppendPadding(collapsed.Size.y - builder.OuterPadding * 2);
            CanvasPanel pagePanel = builder.AppendFixed(new CanvasPanel("Page"), UICommon.ControlHeight);
            using (PanelBuilder page = new PanelBuilder(pagePanel))
            {
                page.Horizontal = true;
                page.InnerPadding = UICommon.Margin;

                CanvasButton previous = page.AppendSquare(new CanvasButton("Previous"));
                previous.ImageOnly(GetImage("IconMinus"));
                previous.OnClicked += BindableFunctions.PrevStatePage;

                CanvasText pageText = page.AppendFlex(new CanvasText("Current"));
                pageText.Alignment = TextAnchor.MiddleCenter;
                pageText.OnUpdate += () => pageText.Text = string.Format(Localization.Get("SAVESTATE_PAGE"),
                    SaveStateManager.currentStateFolder + 1, SaveStateManager.savePages);

                CanvasButton next = page.AppendSquare(new CanvasButton("Next"));
                next.ImageOnly(GetImage("IconPlus"));
                next.OnClicked += BindableFunctions.NextStatePage;
            }

            CanvasText operation = builder.AppendFixed(new CanvasText("CurrentOperation"), UICommon.ControlHeight);
            operation.Alignment = TextAnchor.MiddleCenter;
            operation.OnUpdate += () => operation.Text = SaveStateManager.inSelectSlotState
                ? string.Format(Localization.Get("SAVESTATE_SELECT_SLOT"),
                    Localization.Get(SaveStateManager.currentStateOperation ?? string.Empty))
                : string.Empty;

            for (int slot = 0; slot < DebugMod.settings.MaxSaveStates; slot++)
            {
                AppendSaveSlot(builder, slot);
            }

            AppendActionGrid(builder,
                new SaveAction("Load Savestate On Death", BindableFunctions.LoadStateOnDeath,
                    () => DebugMod.stateOnDeath),
                new SaveAction("Override Lockout", BindableFunctions.OverrideLoadLockout,
                    () => DebugMod.overrideLoadLockout),
                new SaveAction("SETTING_SAVESTATE_FIXES",
                    () => DebugMod.settings.SaveStateGlitchFixes = !DebugMod.settings.SaveStateGlitchFixes,
                    () => DebugMod.settings.SaveStateGlitchFixes),
                new SaveAction("SETTING_NUMPAD_SAVESTATES",
                    () => DebugMod.SetNumPadForSaveStates(!DebugMod.settings.NumPadForSaveStates),
                    () => DebugMod.settings.NumPadForSaveStates),
                new SaveAction("SETTING_RESET_STATE", BindableFunctions.Reset, null),
                new SaveAction("SETTING_RESET_KEYBINDS", DebugMod.ResetKeyBinds, null));

            builder.Build();
            Size = expanded.Size;
        }

        public void ToggleExpanded()
        {
            if (SaveStateManager.inSelectSlotState)
            {
                ConfirmDialog.Instance?.Hide();
                DebugMod.settings.SaveStatePanelExpanded = false;
                SaveStateManager.CancelSlotSelection();
                return;
            }

            DebugMod.settings.SaveStatePanelExpanded = !DebugMod.settings.SaveStatePanelExpanded;
        }

        internal void RequestSelectSaveSlot(int slot, CanvasButton anchor = null)
        {
            if (!SaveStateManager.inSelectSlotState) return;
            if (anchor == null)
            {
                Dictionary<int, CanvasButton> buttons = IsWriteOperation() ? _writeSlotButtons : _readSlotButtons;
                buttons.TryGetValue(slot, out anchor);
            }

            string operation = SaveStateManager.currentStateOperation ?? string.Empty;
            bool loads = operation.IndexOf("load", StringComparison.OrdinalIgnoreCase) >= 0;
            if (loads && !SlotHasState(slot))
            {
                Console.AddLine("No savestate exists in slot " + slot);
                return;
            }

            bool overwrites = operation.IndexOf("save", StringComparison.OrdinalIgnoreCase) >= 0 &&
                              SlotHasState(slot);
            if (overwrites && anchor != null)
            {
                ConfirmDialog.Instance.Toggle(anchor, Localization.Get("SAVESTATE_OVERWRITE"),
                    () => SaveStateManager.SelectSlotFromUi(slot));
                return;
            }

            ConfirmDialog.Instance?.Hide();
            SaveStateManager.SelectSlotFromUi(slot);
        }

        private void AppendSaveSlot(PanelBuilder builder, int slot)
        {
            CanvasPanel panel = builder.AppendFixed(new CanvasPanel("SaveSlot" + slot), UICommon.ControlHeight);
            using PanelBuilder row = new PanelBuilder(panel);
            row.Horizontal = true;
            row.InnerPadding = UICommon.Margin;

            CanvasText label = row.AppendFlex(new CanvasText("Label"));
            label.Alignment = TextAnchor.MiddleLeft;
            label.OnUpdate += () => label.Text = _saveSlotInfo.TryGetValue(slot, out string[] info)
                ? $"{slot}: {string.Join(" - ", info)}"
                : $"{slot}: {Localization.Get("SAVESTATE_SLOT_EMPTY")}";

            CanvasButton read = row.AppendFixed(new CanvasButton("Read"), FileButtonWidth);
            _readSlotButtons[slot] = read;
            read.Text.Text = Localization.Get("SAVESTATE_FILE_READ");
            read.OnUpdate += () => read.Toggled = SaveStateManager.inSelectSlotState && IsReadOperation();
            read.OnClicked += () =>
            {
                if (SaveStateManager.inSelectSlotState)
                {
                    if (IsReadOperation()) RequestSelectSaveSlot(slot, read);
                    else SaveStateManager.CancelSlotSelection();
                    return;
                }

                Run("Read file slot", () => DebugMod.saveStateManager.ReadFileSlotToQuickState(slot));
            };

            CanvasButton write = row.AppendFixed(new CanvasButton("Write"), FileButtonWidth);
            _writeSlotButtons[slot] = write;
            write.Text.Text = Localization.Get("SAVESTATE_FILE_WRITE");
            write.OnUpdate += () => write.Toggled = SaveStateManager.inSelectSlotState && IsWriteOperation();
            write.OnClicked += () =>
            {
                if (SaveStateManager.inSelectSlotState)
                {
                    if (IsWriteOperation()) RequestSelectSaveSlot(slot, write);
                    else SaveStateManager.CancelSlotSelection();
                    return;
                }

                Action action = () => Run("Write quickslot to file", () =>
                    DebugMod.saveStateManager.WriteQuickStateToFile(slot));
                if (SaveStateManager.quickState == null || !SaveStateManager.quickState.IsSet())
                {
                    action();
                    return;
                }

                if (SlotHasState(slot))
                {
                    ConfirmDialog.Instance.Toggle(write, Localization.Get("SAVESTATE_OVERWRITE"), action);
                }
                else
                {
                    action();
                }
            };
        }

        private static void AppendActionGrid(PanelBuilder builder,
            params SaveAction[] actions)
        {
            const int columns = 2;
            for (int index = 0; index < actions.Length; index += columns)
            {
                CanvasPanel rowPanel = builder.AppendFixed(new CanvasPanel("ActionRow" + builder.GetCurrentLength()),
                    UICommon.ControlHeight);
                using PanelBuilder row = new PanelBuilder(rowPanel);
                row.Horizontal = true;
                row.InnerPadding = UICommon.Margin;
                float cellWidth = (rowPanel.Size.x - UICommon.Margin) / columns;

                for (int column = 0; column < columns; column++)
                {
                    int actionIndex = index + column;
                    if (actionIndex >= actions.Length)
                    {
                        row.AppendPadding(cellWidth);
                        continue;
                    }

                    SaveAction item = actions[actionIndex];
                    CanvasButton button = row.AppendFixed(new CanvasButton(item.Label), cellWidth);
                    button.Text.Text = Localization.Get(item.Label);
                    button.OnClicked += () => Run(item.Label, item.Action);
                    if (item.State != null) button.OnUpdate += () => button.Toggled = item.State();
                }
            }
        }

        private static CanvasButton CreateButton(string name, string label, Action action)
        {
            CanvasButton button = new CanvasButton(name);
            button.Text.Text = Localization.Get(label);
            button.OnClicked += () => Run(label, action);
            return button;
        }

        private static void Run(string name, Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                DebugMod.instance?.LogError($"Error running {name}: {exception}");
            }
        }

        private static bool IsOperation(string operation) => SaveStateManager.inSelectSlotState &&
                                                              SaveStateManager.currentStateOperation == operation;

        private static bool IsReadOperation() => IsOperation("Load file to quickslot") ||
                                                 IsOperation("Load new state from file");

        private static bool IsWriteOperation() => IsOperation("Quickslot save to file") ||
                                                  IsOperation("Save new state to file");

        private static Texture2D GetImage(string name)
        {
            return UICommon.images.TryGetValue(name, out Texture2D texture) ? texture : UICommon.panelBG;
        }

        private static bool SlotHasState(int slot)
        {
            return SaveStateManager.GetSaveStatesInfo().ContainsKey(slot);
        }

        private void UpdateSaveSlotInfo()
        {
            if (Time.realtimeSinceStartup < _lastSaveInfoUpdate + 0.25f) return;
            _lastSaveInfoUpdate = Time.realtimeSinceStartup;
            _saveSlotInfo.Clear();
            foreach (KeyValuePair<int, string[]> pair in SaveStateManager.GetSaveStatesInfo())
            {
                _saveSlotInfo[pair.Key] = pair.Value;
            }
        }

        private sealed class SaveAction
        {
            internal readonly string Label;
            internal readonly Action Action;
            internal readonly Func<bool> State;

            internal SaveAction(string label, Action action, Func<bool> state)
            {
                Label = label;
                Action = action;
                State = state;
            }
        }
    }
}
