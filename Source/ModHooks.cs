using System;
using HarmonyLib;
using UnityEngine;

namespace DebugMod
{
    [HarmonyPatch]
    internal static class ModHooks
    {
        public static event Action<SaveGameData> AfterSavegameLoadHook;
        public static event Action ApplicationQuitHook;
        public static event Action BeforePlayerDeadHook;
        public static event Func<string, string> BeforeSceneLoadHook;
        public static event Action<GameObject> ColliderCreateHook;
        public static event Action CursorHook;
        public static event Action NewGameHook;
        public static event Func<int, int> TakeHealthHook;

        private static event Action finishedLoadingModsHook;
        private static bool finishedLoadingModsInvoked;

        public static event Action FinishedLoadingModsHook
        {
            add
            {
                finishedLoadingModsHook += value;
                if (finishedLoadingModsInvoked) value();
            }
            remove => finishedLoadingModsHook -= value;
        }

        internal static void InvokeFinishedLoadingMods()
        {
            if (finishedLoadingModsInvoked) return;

            finishedLoadingModsInvoked = true;
            finishedLoadingModsHook?.Invoke();
        }

        [HarmonyPatch(typeof(OnScreenDebugInfo), "Awake")]
        [HarmonyPostfix]
        private static void OnScreenDebugInfoAwake()
        {
            InvokeFinishedLoadingMods();
        }

        [HarmonyPatch(typeof(GameManager), "SetLoadedGameData", typeof(SaveGameData), typeof(int))]
        [HarmonyPostfix]
        private static void GameManagerSetLoadedGameData(SaveGameData saveGameData)
        {
            AfterSavegameLoadHook?.Invoke(saveGameData);
        }

        [HarmonyPatch(typeof(GameManager), "OnApplicationQuit")]
        [HarmonyPostfix]
        private static void GameManagerOnApplicationQuit()
        {
            ApplicationQuitHook?.Invoke();
        }

        [HarmonyPatch(typeof(GameManager), nameof(GameManager.PlayerDead), typeof(float))]
        [HarmonyPrefix]
        private static void GameManagerPlayerDead()
        {
            BeforePlayerDeadHook?.Invoke();
        }

        [HarmonyPatch(typeof(GameManager), nameof(GameManager.BeginSceneTransition))]
        [HarmonyPrefix]
        private static void GameManagerBeginSceneTransition(GameManager.SceneLoadInfo info)
        {
            if (info != null) info.SceneName = InvokeBeforeSceneLoad(info.SceneName);
        }

        [HarmonyPatch(typeof(GameManager), nameof(GameManager.LoadScene))]
        [HarmonyPrefix]
        private static void GameManagerLoadScene(ref string destScene)
        {
            destScene = InvokeBeforeSceneLoad(destScene);
        }

        [HarmonyPatch(typeof(GameManager), nameof(GameManager.LoadSceneAdditive))]
        [HarmonyPrefix]
        private static void GameManagerLoadSceneAdditive(ref string destScene)
        {
            destScene = InvokeBeforeSceneLoad(destScene);
        }

        [HarmonyPatch(typeof(PlayMakerUnity2DProxy), nameof(PlayMakerUnity2DProxy.Start))]
        [HarmonyPostfix]
        private static void PlayMakerUnity2DProxyStart(PlayMakerUnity2DProxy __instance)
        {
            ColliderCreateHook?.Invoke(__instance.gameObject);
        }

        [HarmonyPatch(typeof(InputHandler), "Update")]
        [HarmonyPostfix]
        private static void InputHandlerUpdate()
        {
            CursorHook?.Invoke();
        }

        [HarmonyPatch(typeof(InputHandler), "SetCursorVisible")]
        [HarmonyPrefix]
        private static void InputHandlerSetCursorVisible(ref bool value)
        {
            if (!DebugMod.settings.ShowCursorWhileUnpaused) return;

            if (UIManager.instance != null && UIManager.instance.inputModule != null)
            {
                UIManager.instance.inputModule.allowMouseInput = true;
            }

            value = true;
        }

        [HarmonyPatch(typeof(GameManager), nameof(GameManager.OnWillActivateFirstLevel))]
        [HarmonyPostfix]
        private static void GameManagerOnWillActivateFirstLevel()
        {
            NewGameHook?.Invoke();
        }

        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.TakeHealth))]
        [HarmonyPrefix]
        private static void PlayerDataTakeHealth(ref int amount)
        {
            Func<int, int> handlers = TakeHealthHook;
            if (handlers == null) return;

            foreach (Func<int, int> handler in handlers.GetInvocationList())
            {
                amount = handler(amount);
            }
        }

        private static string InvokeBeforeSceneLoad(string sceneName)
        {
            Func<string, string> handlers = BeforeSceneLoadHook;
            if (handlers == null) return sceneName;

            foreach (Func<string, string> handler in handlers.GetInvocationList())
            {
                sceneName = handler(sceneName);
            }

            return sceneName;
        }
    }
}
