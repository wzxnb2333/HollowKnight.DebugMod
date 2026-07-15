using System;
using System.Collections.Generic;
using DebugMod.Helpers;
using DebugMod.UI.Canvas;
using InControl;
using UnityEngine;

namespace DebugMod.UI
{
    public sealed class InfoPanelView : CanvasPanel
    {
        private static int ListingHeight => Math.Max(10, UICommon.ScaleHeight(17));
        private static float FullWidth => UICommon.LeftSideWidth;
        private static float MinimalWidth => UICommon.LeftSideWidth;

        private readonly CanvasPanel full;
        private readonly CanvasPanel minimal;
        private readonly Dictionary<string, CanvasPanel> custom = new Dictionary<string, CanvasPanel>();
        private string mode;

        public static InfoPanelView Instance { get; private set; }

        public static void BuildPanel()
        {
            Instance?.Destroy();
            Instance = new InfoPanelView();
            Instance.Build();
        }

        private InfoPanelView() : base(nameof(InfoPanelView))
        {
            mode = DebugMod.settings.CurrentInfoPanelName;
            Size = ModeSize(InfoPanel.MainInfoPanelName);
            LocalPosition = ModePosition(Size);

            full = Add(new CanvasPanel("Full"));
            full.CollapseMode = CollapseMode.Deny;
            full.Size = new Vector2(FullWidth, UICommon.ScaleHeight(500));
            BuildFullPanel(full);

            minimal = Add(new CanvasPanel("Minimal"));
            minimal.CollapseMode = CollapseMode.Deny;
            minimal.Size = new Vector2(MinimalWidth, UICommon.ScaleHeight(180));
            BuildMinimalPanel(minimal);

            foreach (KeyValuePair<string, InfoPanel.CustomPanelDefinition> entry in InfoPanel.CustomPanels)
            {
                CanvasPanel panel = Add(new CanvasPanel("Custom" + entry.Key));
                panel.CollapseMode = CollapseMode.Deny;
                BuildCustomPanel(panel, entry.Value);
                custom.Add(entry.Key, panel);
            }

            SetMode(mode, true);
        }

        public void SetMode(string panelName)
        {
            SetMode(panelName, false);
        }

        private void SetMode(string panelName, bool force)
        {
            if (!force && mode == panelName) return;

            mode = panelName;
            Size = ModeSize(panelName);
            LocalPosition = ModePosition(Size);
            full.ActiveSelf = panelName == InfoPanel.MainInfoPanelName;
            minimal.ActiveSelf = panelName == InfoPanel.MinimalInfoPanelName;
            foreach (KeyValuePair<string, CanvasPanel> entry in custom)
            {
                entry.Value.ActiveSelf = entry.Key == panelName;
            }
        }

        private Vector2 ModeSize(string panelName)
        {
            if (custom.TryGetValue(panelName, out CanvasPanel panel)) return panel.Size;
            return panelName == InfoPanel.MinimalInfoPanelName
                ? new Vector2(MinimalWidth, UICommon.ScaleHeight(180))
                : new Vector2(FullWidth, UICommon.ScaleHeight(500));
        }

        private static Vector2 ModePosition(Vector2 size)
        {
            return new Vector2(UICommon.ScreenMargin,
                Screen.height - UICommon.ConsoleHeight - size.y - UICommon.ScreenMargin * 2f);
        }

        private static void BuildCustomPanel(CanvasPanel panel, InfoPanel.CustomPanelDefinition definition)
        {
            if (definition.ShowSprite)
            {
                CanvasImage background = panel.Add(new CanvasImage("Background") { IsBackground = true });
                background.SetImage(UICommon.images.TryGetValue("StatusPanelBG", out Texture2D texture)
                    ? texture
                    : UICommon.panelBG);
            }

            float xScale = FullWidth / 600f;
            float maxY = 80f;
            int index = 0;
            foreach (InfoPanel.CustomInfoEntry entry in definition.Entries)
            {
                float y = UICommon.ScaleHeight((int)Math.Max(0f, entry.Y));
                float labelX = Math.Max(0f, entry.XLabel * xScale);
                float valueX = Math.Max(labelX + UICommon.Margin, entry.XInfo * xScale);
                float rowHeight = ListingHeight;

                CanvasText label = panel.Add(new CanvasText("Label" + index));
                label.LocalPosition = new Vector2(labelX, y);
                label.Size = new Vector2(Math.Max(UICommon.Margin, valueX - labelX - UICommon.Margin), rowHeight);
                label.Alignment = TextAnchor.MiddleLeft;
                label.Text = entry.Label;

                CanvasText value = panel.Add(new CanvasText("Value" + index));
                value.LocalPosition = new Vector2(valueX, y);
                value.Size = new Vector2(Math.Max(UICommon.Margin, FullWidth - valueX - UICommon.Margin), rowHeight);
                value.Font = UICommon.trajanNormal;
                value.Alignment = TextAnchor.MiddleLeft;
                value.OnUpdate += () => value.Text = entry.Value();

                maxY = Math.Max(maxY, entry.Y + 30f);
                index++;
            }

            panel.Size = new Vector2(FullWidth, UICommon.ScaleHeight((int)maxY));
        }

        private static void BuildFullPanel(CanvasPanel panel)
        {
            float margin = UICommon.Margin;
            float columnWidth = (FullWidth - margin * 2f) / 2f;

            float y = margin;
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_HEROSTATE", () => HeroController.instance.hero_state.ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_VELOCITY", () => HeroController.instance.current_velocity.ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_POSITION", InfoPanel.GetHeroPos);
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_NAILDAMAGE", GetNailDamage);
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_HEALTH", () => PlayerData.instance.health + " / " + PlayerData.instance.maxHealth);
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_SOUL", () => (PlayerData.instance.MPCharge + PlayerData.instance.MPReserve).ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_COMPLETION", () => PlayerData.instance.completionPercentage + "%");
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_GRUBS", () => PlayerData.instance.grubsCollected + " / 46");
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_INVULNERABLE", () => Bool(HeroController.instance.cState.invulnerable));
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_INVINCIBLE", () => Bool(PlayerData.instance.isInvincible));
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_DAMAGESTATE", () => HeroController.instance.damageMode.ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_DEAD", () => Bool(HeroController.instance.cState.dead));
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_HAZARDDEATH", () => HeroController.instance.cState.hazardDeath.ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_SCENENAME", DebugMod.GetSceneName);
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_TRANSITIONING", () => Bool(HeroController.instance.cState.transitioning));
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_TRANSITIONSTATE", InfoPanel.GetTransState);
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_ISGAMEPLAY", () => Bool(DebugMod.GM.IsGameplayScene()));
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_GAMESTATE", () => GameManager.instance.gameState.ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_UISTATE", () => UIManager.instance.uiState.ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_HEROPAUSED", () => Bool(HeroController.instance.cState.isPaused));
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_CAMERAMODE", () => DebugMod.RefCamera.mode.ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_SESSIONTIME", GetSessionTime);
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_LOADTIME", () => DebugMod.GetLoadTime() + "s");
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_MOVERAW", GetMoveRaw);
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_MOVEVECTOR", () => DebugMod.IH.inputActions.moveVector.Vector.ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_KEYPRESSED", () => Bool(InputManager.AnyKeyIsPressed));
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_MOVEPRESSED", () => Bool(DebugMod.IH.inputActions.left.IsPressed || DebugMod.IH.inputActions.right.IsPressed));

            y = margin;
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_ACCEPTINPUT", () => Bool(HeroController.instance.acceptingInput));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_RELINQUISHED", () => Bool(HeroController.instance.controlReqlinquished));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_ATBENCH", () => Bool(PlayerData.instance.atBench));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_DASHING", () => Bool(HeroController.instance.cState.dashing));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_JUMPING", () => Bool(HeroController.instance.cState.jumping || HeroController.instance.cState.doubleJumping));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_SUPERDASHING", () => Bool(HeroController.instance.cState.superDashing));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_FALLING", () => Bool(HeroController.instance.cState.falling));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_HARDLAND", () => Bool(HeroController.instance.cState.willHardLand));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_SWIMMING", () => Bool(HeroController.instance.cState.swimming));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_RECOILING", () => Bool(HeroController.instance.cState.recoiling));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_WALLLOCKED", () => Bool(HeroController.instance.wallLocked));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_WALLJUMPING", () => Bool(HeroController.instance.cState.wallJumping));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_WALLTOUCHING", () => Bool(HeroController.instance.cState.touchingWall));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_WALLSLIDING", () => Bool(HeroController.instance.cState.wallSliding));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_WALLLEFT", () => Bool(HeroController.instance.touchingWallL));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_WALLRIGHT", () => Bool(HeroController.instance.touchingWallR));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_ATTACKING", () => Bool(HeroController.instance.cState.attacking));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_CANCAST", () => Bool(HeroController.instance.CanCast()));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_CANSUPERDASH", () => Bool(HeroController.instance.CanSuperDash()));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_CANQUICKMAP", () => Bool(HeroController.instance.CanQuickMap()));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_CANINVENTORY", () => Bool(HeroController.instance.CanOpenInventory()));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_CANWARP", () => Bool(DreamBool("Dream Warp Allowed")));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_CANDREAMGATE", () => Bool(DreamBool("Can Dream Gate")));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_DREAMGATEALLOWED", () => Bool(DreamBool("Dream Gate Allowed")));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_INPUTX", () => DebugMod.IH.inputX.ToString());
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_FRAMECOUNTER", () => BindableFunctions.frameCounter.ToString());
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_GAMETIME", GetGameTime);
        }

        private static void BuildMinimalPanel(CanvasPanel panel)
        {
            float y = UICommon.Margin;
            float columnWidth = MinimalWidth / 2f;
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_VELOCITY", () => HeroController.instance.current_velocity.ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_SOUL", () => (PlayerData.instance.MPCharge + PlayerData.instance.MPReserve).ToString());
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_NAILDAMAGE", GetNailDamage);
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_COMPLETION", () => PlayerData.instance.completionPercentage + "%");
            Append(panel, 0, ref y, columnWidth, "INFOPANEL_SCENENAME", DebugMod.GetSceneName);

            y = UICommon.Margin;
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_POSITION", InfoPanel.GetHeroPos);
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_CANSUPERDASH", () => Bool(HeroController.instance.CanSuperDash()));
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_GRUBS", () => PlayerData.instance.grubsCollected + " / 46");
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_CURRENTSAVESTATE", GetQuickState);
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_CURRENTSLOT", GetCurrentSlot);
            Append(panel, 1, ref y, columnWidth, "INFOPANEL_HARDLAND", () => Bool(HeroController.instance.cState.willHardLand));
        }

        private static void Append(CanvasPanel panel, int column, ref float y, float columnWidth, string labelKey, Func<string> value)
        {
            float x = UICommon.Margin + column * columnWidth;
            float labelWidth = columnWidth * .48f;

            CanvasText label = panel.Add(new CanvasText(labelKey + "Label"));
            label.LocalPosition = new Vector2(x, y);
            label.Size = new Vector2(labelWidth, ListingHeight);
            label.Alignment = TextAnchor.MiddleLeft;
            label.Text = Localization.Get(labelKey);

            CanvasText info = panel.Add(new CanvasText(labelKey + "Value"));
            info.LocalPosition = new Vector2(x + labelWidth, y);
            info.Size = new Vector2(columnWidth - labelWidth - UICommon.Margin, ListingHeight);
            info.Font = UICommon.trajanNormal;
            info.Alignment = TextAnchor.MiddleLeft;
            info.OnUpdate += () => info.Text = value();

            y += ListingHeight;
        }

        private static string GetNailDamage()
        {
            if (DebugMod.RefKnightSlash == null) return PlayerData.instance.nailDamage.ToString();
            return DebugMod.RefKnightSlash.FsmVariables.GetFsmInt("damageDealt").Value + " (" + PlayerData.instance.nailDamage + ")";
        }

        private static bool DreamBool(string name)
        {
            return DebugMod.RefDreamNail != null && DebugMod.RefDreamNail.FsmVariables.GetFsmBool(name).Value;
        }

        private static string GetSessionTime()
        {
            TimeSpan time = TimeSpan.FromSeconds(Time.realtimeSinceStartup);
            return string.Format("{0:00}:{1:00}:{2:00}", (int)time.TotalHours, time.Minutes, time.Seconds);
        }

        private static string GetGameTime()
        {
            TimeSpan time = TimeSpan.FromSeconds(BindableFunctions.frameCounter * .02);
            return string.Format("{0:00}:{1:00}.{2:00}", time.Minutes, time.Seconds, time.Milliseconds / 10);
        }

        private static string GetMoveRaw()
        {
            return "L: " + DebugMod.IH.inputActions.left.RawValue + " R: " + DebugMod.IH.inputActions.right.RawValue;
        }

        private static string GetQuickState()
        {
            return SaveStateManager.quickState.IsSet()
                ? SaveStateManager.quickState.GetSaveStateID()
                : Localization.Get("INFOPANEL_NONE");
        }

        private static string GetCurrentSlot()
        {
            int slot = SaveStateManager.GetCurrentSlot();
            return slot < 0 ? Localization.Get("INFOPANEL_NONE") : slot.ToString();
        }

        private static string Bool(bool value) => value ? "✓" : "X";
    }
}
