using System;
using System.Collections.Generic;
using DebugMod.Helpers;
using DebugMod.UI.Canvas;
using UnityEngine;

namespace DebugMod.UI
{
    public sealed class EnemiesPanelView : CanvasPanel
    {
        private const int MaxListings = 100;
        private static int ListingHeight => Math.Max(14, UICommon.ScaleHeight(18));

        private readonly List<Listing> listings = new List<Listing>();
        private readonly CanvasPanel listingsPanel;
        private readonly CanvasScrollView scrollView;
        private readonly CanvasText status;
        private readonly CanvasButton collision;
        private readonly CanvasButton hpBars;
        private readonly CanvasButton autoScan;

        public static EnemiesPanelView Instance { get; private set; }

        public static void BuildPanel()
        {
            Instance?.Destroy();
            Instance = new EnemiesPanelView();
            Instance.Build();
        }

        private EnemiesPanelView() : base(nameof(EnemiesPanelView))
        {
            LocalPosition = new Vector2(Screen.width - UICommon.ScreenMargin - UICommon.RightSideWidth,
                UICommon.MainPanelHeight + UICommon.ScreenMargin * 2f);
            Size = new Vector2(UICommon.RightSideWidth,
                Math.Max(UICommon.ScaleHeight(180), Screen.height - UICommon.MainPanelHeight - UICommon.ScreenMargin * 3f));

            UICommon.AddBackground(this);

            using (PanelBuilder builder = new PanelBuilder(this))
            {
                builder.OuterPadding = ContentMargin(UICommon.Margin);
                builder.InnerPadding = UICommon.Margin;

                CanvasPanel header = builder.AppendFixed(new CanvasPanel("Header"), UICommon.ControlHeight);
                header.CollapseMode = CollapseMode.Deny;
                using (PanelBuilder row = new PanelBuilder(header))
                {
                    row.Horizontal = true;
                    CanvasText title = row.AppendFlex(new CanvasText("Title"));
                    title.Text = Localization.Get("ENEMIES_TITLE");
                    title.Font = UICommon.trajanBold;
                    title.Alignment = TextAnchor.MiddleLeft;

                    collision = AddHeaderButton(row, "Collision", "ENEMIES_COLLISION",
                        BindableFunctions.ToggleEnemyCollision);
                    hpBars = AddHeaderButton(row, "HPBars", "ENEMIES_HPBARS",
                        BindableFunctions.ToggleEnemyHPBars);
                    autoScan = AddHeaderButton(row, "AutoScan", "ENEMIES_AUTOSCAN",
                        BindableFunctions.ToggleEnemyAutoScan);
                    AddHeaderButton(row, "Scan", "ENEMIES_SCAN", BindableFunctions.EnemyScan);
                }

                scrollView = builder.AppendFlex(new CanvasScrollView("ListingsScrollView"));
                scrollView.Margin = new Vector2(-UICommon.BORDER_THICKNESS, -UICommon.BORDER_THICKNESS);
                listingsPanel = scrollView.SetContent(new CanvasPanel("Listings"));
                listingsPanel.Size = scrollView.Size;

                using (PanelBuilder listingBuilder = new PanelBuilder(listingsPanel))
                {
                    listingBuilder.DynamicLength = true;
                    listingBuilder.InnerPadding = UICommon.Margin;
                    for (int i = 0; i < MaxListings; i++)
                    {
                        AddListing(listingBuilder, i);
                    }
                }

                status = builder.AppendFixed(new CanvasText("Status"), UICommon.ControlHeight);
                status.Alignment = TextAnchor.MiddleLeft;
            }

            Refresh(Array.Empty<EnemyData>());
        }

        private static CanvasButton AddHeaderButton(PanelBuilder row, string name, string label,
            Action clicked)
        {
            row.AppendPadding(UICommon.Margin);
            CanvasButton button = row.AppendFixed(new CanvasButton(name), UICommon.ScaleWidth(72));
            button.Text.Text = Localization.Get(label);
            button.OnClicked += clicked;
            return button;
        }

        private void AddListing(PanelBuilder listingBuilder, int index)
        {
            CanvasPanel panel = listingBuilder.AppendFixed(new CanvasPanel("Enemy" + index), ListingHeight);
            panel.CollapseMode = CollapseMode.Deny;

            CanvasText name;
            CanvasText health;
            using (PanelBuilder row = new PanelBuilder(panel))
            {
                row.Horizontal = true;
                name = row.AppendFlex(new CanvasText("Name"));
                name.Alignment = TextAnchor.MiddleLeft;

                health = row.AppendFixed(new CanvasText("Health"), UICommon.ScaleWidth(70));
                health.Alignment = TextAnchor.MiddleLeft;

                CanvasButton delete = row.AppendSquare(new CanvasButton("Delete"));
                SetIcon(delete, "IconX");
                delete.OnClicked += () => EnemiesPanel.DeleteEnemy(index);

                row.AppendPadding(UICommon.Margin);
                CanvasButton clone = row.AppendSquare(new CanvasButton("Clone"));
                SetIcon(clone, "IconPlus");
                clone.OnClicked += () => EnemiesPanel.CloneEnemy(index);

                row.AppendPadding(UICommon.Margin);
                CanvasButton infinite = row.AppendSquare(new CanvasButton("InfiniteHealth"));
                SetIcon(infinite, "IconShield");
                infinite.OnClicked += () => EnemiesPanel.SetInfiniteHealth(index);
            }

            panel.ActiveSelf = false;
            listings.Add(new Listing(panel, name, health));
        }

        private static void SetIcon(CanvasButton button, string name)
        {
            button.RemoveText();
            if (UICommon.images.TryGetValue(name, out Texture2D texture)) button.SetImage(texture);
        }

        public void Refresh(IReadOnlyList<EnemyData> enemies)
        {
            int shown = Math.Min(enemies.Count, listings.Count);
            for (int i = 0; i < listings.Count; i++)
            {
                Listing listing = listings[i];
                bool active = i < shown;
                listing.Panel.ActiveSelf = active;
                if (!active) continue;

                EnemyData enemy = enemies[i];
                listing.Name.Text = enemy.gameObject.name;
                listing.Health.Text = enemy.HM.hp + "/" + enemy.maxHP;
            }

            if (shown == 0)
            {
                status.Text = Localization.Get("ENEMIES_NOENEMIES");
                listingsPanel.Size = new Vector2(listingsPanel.Size.x, scrollView.Size.y);
            }
            else
            {
                status.Text = enemies.Count > listings.Count
                    ? string.Format(Localization.Get("ENEMIES_OVERFLOWFORMAT"), enemies.Count - listings.Count)
                    : string.Empty;
                Listing last = listings[shown - 1];
                listingsPanel.Size = new Vector2(listingsPanel.Size.x,
                    Math.Max(scrollView.Size.y, last.Panel.LocalPosition.y + last.Panel.Size.y));
            }

            collision.Toggled = EnemiesPanel.hitboxes;
            hpBars.Toggled = EnemiesPanel.hpBars;
            autoScan.Toggled = EnemiesPanel.autoUpdate;
        }

        private sealed class Listing
        {
            public readonly CanvasPanel Panel;
            public readonly CanvasText Name;
            public readonly CanvasText Health;

            public Listing(CanvasPanel panel, CanvasText name, CanvasText health)
            {
                Panel = panel;
                Name = name;
                Health = health;
            }
        }
    }
}
