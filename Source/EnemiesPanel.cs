using System;
using System.Collections.Generic;
using System.Linq;
using DebugMod.UI;
using GlobalEnums;
using UnityEngine;

namespace DebugMod
{
    public static class EnemiesPanel
    {
        public static bool autoUpdate;
        public static bool hpBars;
        public static bool hitboxes;
        public static readonly List<EnemyData> enemyPool = new List<EnemyData>();

        private static readonly List<EnemyData> visibleEnemies = new List<EnemyData>();
        private static float lastTime;

        public static GameObject parent { get; private set; }

        public static void BuildMenu(GameObject canvas)
        {
            parent = canvas;
            EnemiesPanelView.BuildPanel();
        }

        internal static void DeleteEnemy(int index)
        {
            if (!TryGetVisible(index, out EnemyData enemy)) return;
            Console.AddLine("Destroying enemy: " + enemy.gameObject.name);
            UnityEngine.Object.DestroyImmediate(enemy.gameObject);
        }

        internal static void CloneEnemy(int index)
        {
            if (!TryGetVisible(index, out EnemyData enemy)) return;

            GameObject clone = UnityEngine.Object.Instantiate(enemy.gameObject, enemy.gameObject.transform.position,
                enemy.gameObject.transform.rotation) as GameObject;
            if (clone == null) return;
            PlayMakerFSM health = FSMUtility.LocateFSM(clone, enemy.FSM.FsmName);
            if (health == null || health.FsmVariables.GetFsmInt("HP") == null) return;

            enemyPool.Add(new EnemyData(health.FsmVariables.GetFsmInt("HP").Value, health,
                clone.GetComponent<tk2dSprite>(), clone));
            Console.AddLine("Cloning enemy as: " + clone.name);
        }

        internal static void SetInfiniteHealth(int index)
        {
            if (!TryGetVisible(index, out EnemyData enemy)) return;
            enemy.SetHP(9999);
            Console.AddLine("HP for enemy: " + enemy.gameObject.name + " is now 9999");
        }

        private static bool TryGetVisible(int index, out EnemyData enemy)
        {
            if (index >= 0 && index < visibleEnemies.Count)
            {
                enemy = visibleEnemies[index];
                return enemy.gameObject != null && enemy.gameObject.activeSelf;
            }

            enemy = default;
            return false;
        }

        public static void Update()
        {
            bool showPanel = DebugMod.settings.EnemiesPanelVisible && !GUIController.HidePanels();
            if (EnemiesPanelView.Instance != null) EnemiesPanelView.Instance.ActiveSelf = showPanel;

            if (!showPanel && !hpBars && !hitboxes)
            {
                if (enemyPool.Count > 0) Reset();
                return;
            }

            CheckForAutoUpdate();
            visibleEnemies.Clear();

            for (int i = 0; i < enemyPool.Count; i++)
            {
                EnemyData enemy = enemyPool[i];
                GameObject gameObject = enemy.gameObject;

                if (gameObject == null || enemy.FSM == null || enemy.FSM.FsmVariables.GetFsmInt("HP") == null)
                {
                    enemy.Destroy();
                    enemyPool.RemoveAt(i--);
                    continue;
                }

                if (!gameObject.activeSelf)
                {
                    enemy.hpBar.ActiveSelf = false;
                    enemy.hitbox.ActiveSelf = false;
                    continue;
                }

                visibleEnemies.Add(enemy);
                int hp = enemy.GetHP();
                if (hp != enemy.HP)
                {
                    enemy.SetHP(hp);
                    if (hpBars) UpdateHealthBarTexture(enemy, hp);
                    enemyPool[i] = enemy;
                }

                UpdateHitbox(enemy);
                UpdateHealthBar(enemy);
            }

            EnemiesPanelView.Instance?.Refresh(visibleEnemies);
        }

        private static void UpdateHealthBarTexture(EnemyData enemy, int hp) => enemy.UpdateHealthBarTexture(hp);

        private static void UpdateHitbox(EnemyData enemy)
        {
            if (!hitboxes || GUIController.ForceHideUI() ||
                !(enemy.boxCollider2D is BoxCollider2D collider) || Camera.main == null)
            {
                if (enemy.hitbox.ActiveSelf) enemy.hitbox.ActiveSelf = false;
                return;
            }

            Bounds bounds = collider.bounds;
            float width = Math.Abs(bounds.max.x - bounds.min.x);
            float height = Math.Abs(bounds.max.y - bounds.min.y);
            Vector2 position = Camera.main.WorldToScreenPoint(collider.transform.position +
                new Vector3(collider.offset.x, collider.offset.y, 0f));
            Vector2 size = (Vector2)Camera.main.WorldToScreenPoint(collider.transform.position +
                new Vector3(width, height, 0f)) - position;

            Quaternion rotation = collider.transform.rotation;
            rotation.eulerAngles = new Vector3(Mathf.Round(rotation.eulerAngles.x / 90f) * 90f,
                Mathf.Round(rotation.eulerAngles.y / 90f) * 90f,
                Mathf.Round(rotation.eulerAngles.z / 90f) * 90f);
            Vector2 pivot = Camera.main.WorldToScreenPoint(collider.transform.position);
            Vector2 pointA = Camera.main.WorldToScreenPoint((Vector2)collider.transform.position + collider.offset);
            pointA -= size / 2f;
            Vector2 pointB = pointA + size;
            pointA = (Vector2)(rotation * (pointA - pivot)) + pivot;
            pointB = (Vector2)(rotation * (pointB - pivot)) + pivot;

            position = new Vector2(Math.Min(pointA.x, pointB.x), Math.Max(pointA.y, pointB.y));
            size = new Vector2(Math.Abs(pointA.x - pointB.x), Math.Abs(pointA.y - pointB.y));
            position.y = Screen.height - position.y;

            enemy.hitbox.LocalPosition = position;
            enemy.hitbox.Size = size;
            if (!enemy.hitbox.ActiveSelf) enemy.hitbox.ActiveSelf = true;
        }

        private static void UpdateHealthBar(EnemyData enemy)
        {
            if (!hpBars || GUIController.ForceHideUI() || Camera.main == null)
            {
                if (enemy.hpBar.ActiveSelf) enemy.hpBar.ActiveSelf = false;
                return;
            }

            Vector2 position = Camera.main.WorldToScreenPoint(enemy.gameObject.transform.position);
            position.y = Screen.height - position.y;

            Bounds bounds = enemy.GetBounds();
            position.y -= (Camera.main.WorldToScreenPoint(bounds.max).y -
                           Camera.main.WorldToScreenPoint(bounds.min).y) / 2f;
            position.x -= enemy.hpBar.Size.x / 2f;

            enemy.hpBar.LocalPosition = position;
            enemy.hpText.Text = enemy.GetHP() + "/" + enemy.maxHP;
            if (!enemy.hpBar.ActiveSelf) enemy.hpBar.ActiveSelf = true;
        }

        public static void Reset()
        {
            foreach (EnemyData enemy in enemyPool)
            {
                enemy.Destroy();
            }

            enemyPool.Clear();
            visibleEnemies.Clear();
            EnemiesPanelView.Instance?.Refresh(visibleEnemies);
        }

        public static bool Ignore(string name)
        {
            return name.IndexOf("Hornet Barb", StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Needle Tink", StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("worm", StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Laser Turret", StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Deep Spikes", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static void RefreshEnemyList()
        {
            if (!DebugMod.settings.EnemiesPanelVisible && !hpBars && !hitboxes) return;

            GameObject[] roots;
            try
            {
                roots = UnityEngine.SceneManagement.SceneManager.GetSceneByName(DebugMod.GetSceneName()).GetRootGameObjects();
            }
            catch
            {
                return;
            }

            foreach (GameObject root in roots)
            {
                foreach (PlayMakerFSM health in root.GetComponentsInChildren<PlayMakerFSM>())
                {
                    TryAddEnemy(health.gameObject, health);
                }
            }

            if (enemyPool.Count > 0)
            {
                Console.AddLine("Enemy data filled, entries added: " + enemyPool.Count);
            }

            EnemyUpdate(200f);
        }

        private static void TryAddEnemy(GameObject gameObject, PlayMakerFSM health)
        {
            if (health == null || Ignore(gameObject.name) || enemyPool.Any(enemy => enemy.gameObject == gameObject)) return;
            if (gameObject.layer != 11 && gameObject.layer != 17 && gameObject.tag != "Boss") return;
            if (health.FsmName != "health_manager_enemy" && health.FsmName != "health_manager") return;
            if (health.FsmVariables.GetFsmInt("HP") == null) return;

            tk2dSprite sprite = gameObject.GetComponent<tk2dSprite>();
            if (gameObject.name.IndexOf("grass", StringComparison.OrdinalIgnoreCase) >= 0 &&
                gameObject.name.IndexOf("hopper", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Transform spriteTransform = gameObject.transform.Find("Sprite");
                if (spriteTransform != null) sprite = spriteTransform.GetComponent<tk2dSprite>();
            }

            enemyPool.Add(new EnemyData(health.FsmVariables.GetFsmInt("HP").Value, health, sprite, gameObject));
        }

        private static void CheckForAutoUpdate()
        {
            if (!autoUpdate || Time.realtimeSinceStartup - lastTime < 2f) return;
            lastTime = Time.realtimeSinceStartup;
            EnemyUpdate(0f);
        }

        public static void EnemyUpdate(float boxSize)
        {
            if (autoUpdate) boxSize = 50f;

            bool canScan = (DebugMod.settings.EnemiesPanelVisible || hpBars || hitboxes)
                           && HeroController.instance != null
                           && !HeroController.instance.cState.transitioning
                           && DebugMod.GM.IsGameplayScene();
            if (!canScan)
            {
                if (autoUpdate && (HeroController.instance == null || !GameManager.instance.IsGameplayScene()))
                {
                    autoUpdate = false;
                    Console.AddLine("Cancelling enemy auto-scan due to weird conditions");
                }
                return;
            }

            int previousCount = enemyPool.Count;
            int layerMask = 1 << (int)PhysLayers.ENEMIES;
            Collider2D[] colliders = Physics2D.OverlapBoxAll(DebugMod.RefKnight.transform.position,
                new Vector2(boxSize, boxSize), 1f, layerMask);
            if (colliders == null) return;

            foreach (Collider2D collider in colliders)
            {
                PlayMakerFSM health = FSMUtility.LocateFSM(collider.gameObject, "health_manager_enemy");
                if (health == null) health = FSMUtility.LocateFSM(collider.gameObject, "health_manager");
                TryAddEnemy(collider.gameObject, health);
            }

            if (enemyPool.Count > previousCount)
            {
                Console.AddLine("EnemyList updated: +" + (enemyPool.Count - previousCount));
            }
        }
    }
}
