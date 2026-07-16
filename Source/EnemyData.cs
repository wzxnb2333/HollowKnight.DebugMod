using DebugMod.UI;
using DebugMod.UI.Canvas;
using UnityEngine;

namespace DebugMod
{
    public struct EnemyData
    {
        public int HP;
        public int maxHP;
        public PlayMakerFSM FSM;
        public tk2dSprite Spr;
        public CanvasPanel hpBar;
        public CanvasPanel hitbox;
        public CanvasText hpText;
        public GameObject gameObject;
        public BoxCollider2D boxCollider2D;

        private CanvasImage hpBarBackground;
        private Texture2D hpBarTexture;
        private Texture2D hitboxTexture;

        public EnemyData(int hp, PlayMakerFSM fsm, tk2dSprite spr, GameObject go)
        {
            HP = hp;
            maxHP = hp;
            FSM = fsm;
            Spr = spr;
            gameObject = go;
            boxCollider2D = Spr?.boxCollider2D ?? gameObject?.GetComponent<BoxCollider2D>();

            hpBarTexture = new Texture2D(120, 40) { name = "DebugModEnemyHealthBar" };
            DrawHealthBar(hpBarTexture, 1f);

            hpBar = new CanvasPanel("EnemyHpBar" + go.GetInstanceID())
            {
                Size = new Vector2(UICommon.ScaleWidth(120), UICommon.ScaleHeight(40)),
                CollapseMode = CollapseMode.Deny
            };
            hpBarBackground = hpBar.Add(new CanvasImage("Background") { IsBackground = true });
            hpBarBackground.SetImage(hpBarTexture);
            hpText = hpBar.Add(new CanvasText("HP")
            {
                Size = hpBar.Size,
                Font = UICommon.arial,
                FontSize = Mathf.Max(10, UICommon.ScaleHeight(20)),
                Alignment = TextAnchor.MiddleCenter
            });
            hpBar.Build();
            hpBar.GameObject.transform.SetSiblingIndex(0);
            hpBar.ActiveSelf = false;

            hitboxTexture = new Texture2D(1, 1) { name = "DebugModEnemyHitbox" };
            Color yellow = Color.yellow;
            yellow.a = .7f;
            hitboxTexture.SetPixel(0, 0, yellow);
            hitboxTexture.Apply();

            hitbox = new CanvasPanel("EnemyHitbox" + go.GetInstanceID())
            {
                Size = Vector2.one,
                CollapseMode = CollapseMode.Deny
            };
            CanvasImage hitboxBackground = hitbox.Add(new CanvasImage("Background") { IsBackground = true });
            hitboxBackground.SetImage(hitboxTexture);
            hitbox.Build();
            hitbox.GameObject.transform.SetSiblingIndex(0);
            hitbox.ActiveSelf = false;
        }

        public void SetHP(int health)
        {
            HP = health;
            if (FSM != null && FSM.FsmVariables.GetFsmInt("HP") != null)
                FSM.FsmVariables.GetFsmInt("HP").Value = health;
        }

        public int GetHP()
        {
            if (FSM == null || FSM.FsmVariables.GetFsmInt("HP") == null) return 0;
            return FSM.FsmVariables.GetFsmInt("HP").Value;
        }

        public void UpdateHealthBarTexture(int health)
        {
            float ratio = maxHP <= 0 ? 0f : (float)health / maxHP;
            DrawHealthBar(hpBarTexture, ratio);
        }

        public void Destroy()
        {
            hpBar?.Destroy();
            hitbox?.Destroy();
            if (hpBarTexture) Object.Destroy(hpBarTexture);
            if (hitboxTexture) Object.Destroy(hitboxTexture);
            hpBarTexture = null;
            hitboxTexture = null;
        }

        public Bounds GetBounds() => Spr?.GetBounds() ?? boxCollider2D?.bounds ??
            new Bounds(gameObject.transform.position, new Vector3(1, 1, 0));

        private static void DrawHealthBar(Texture2D texture, float ratio)
        {
            for (int x = 0; x < texture.width; x++)
            {
                for (int y = 0; y < texture.height; y++)
                {
                    bool border = x < 3 || x > 116 || y < 3 || y > 36;
                    texture.SetPixel(x, y, border ? Color.black :
                        ratio >= (x - 2f) / 117f ? Color.red : Color.clear);
                }
            }

            texture.Apply();
        }
    }
}
