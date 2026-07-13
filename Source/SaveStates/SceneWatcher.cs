using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using HarmonyLib;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
using USceneManager = UnityEngine.SceneManagement.SceneManager;

namespace DebugMod
{
    [HarmonyPatch]
    public static class SceneWatcher
    {
        private static List<LoadedSceneInfo> scenes;
        public static ReadOnlyCollection<LoadedSceneInfo> LoadedScenes => scenes.AsReadOnly();

        private static Dictionary<Scene, int> scenesWithManager;
        private static bool initialized;
        private static LoadedSceneInfo activeTransition;

        private static void AddScene(Scene scene, LoadSceneMode mode, bool checkSceneManager = true)
        {
            if (mode == LoadSceneMode.Single)
                scenes.Clear();

            LoadedSceneInfo d = new LoadedSceneInfo(scene.name, scene.name);
            scenes.Add(d);

            if (checkSceneManager && Object.FindObjectsOfType<SceneManager>().Any(m => m.gameObject.scene == scene))
                scenesWithManager.Add(scene, d.id);
        }

        public static void Init()
        {
            if (initialized) return;

            scenesWithManager = new();
            scenes = new();

            for (int i = 0; i < USceneManager.sceneCount; i++)
                AddScene(USceneManager.GetSceneAt(i), LoadSceneMode.Additive, false);
            
            USceneManager.sceneLoaded += SceneLoaded;
            USceneManager.sceneUnloaded += SceneUnloaded;
            initialized = true;
        }

        public static void Dispose()
        {
            if (!initialized) return;

            USceneManager.sceneLoaded -= SceneLoaded;
            USceneManager.sceneUnloaded -= SceneUnloaded;
            if (activeTransition != null && GameManager.instance != null)
            {
                GameManager.instance.OnFinishedSceneTransition -= activeTransition.FinishedSceneTransitionHook;
            }
            activeTransition = null;
            LoadedSceneInfo.EndSceneNameOverride();
            initialized = false;
        }

        private static void SceneLoaded(Scene scene, LoadSceneMode mode) => AddScene(scene, mode);

        private static void SceneUnloaded(Scene scene)
        {
            int index = scenes.FindIndex(info => info.name == scene.name);
            if (index >= 0) scenes.RemoveAt(index);
        }

        [HarmonyPatch(typeof(global::SceneManager), "Start")]
        [HarmonyPostfix]
        private static void SceneManagerStart(global::SceneManager __instance)
        {
            if (scenesWithManager == null || scenes == null) return;
            if (!scenesWithManager.TryGetValue(__instance.gameObject.scene, out int id)) return;

            LoadedSceneInfo sceneInfo = scenes.FirstOrDefault(info => info.id == id);
            scenesWithManager.Remove(__instance.gameObject.scene);

            if (sceneInfo != null) sceneInfo.activeSceneWhenLoaded = GameManager.instance.sceneName;
        }

        [HarmonyPatch(typeof(GameManager), nameof(GameManager.UpdateSceneName))]
        [HarmonyPrefix]
        private static bool GameManagerUpdateSceneName(GameManager __instance)
        {
            if (LoadedSceneInfo.SceneNameOverride == null) return true;

            __instance.sceneName = LoadedSceneInfo.SceneNameOverride;
            return false;
        }
        
        public class LoadedSceneInfo
        {
            private static int counter = 0;
            internal static string SceneNameOverride { get; private set; }
            
            public readonly string name;
            public string activeSceneWhenLoaded { get; internal set; }
            public readonly int id;

            public LoadedSceneInfo(string name, string activeSceneName)
            {
                this.name = name;
                this.id = counter++;
                this.activeSceneWhenLoaded = activeSceneName;
            }

            public void LoadHook()
            {
                if (activeTransition != null)
                    GameManager.instance.OnFinishedSceneTransition -= activeTransition.FinishedSceneTransitionHook;

                activeTransition = this;
                BeginSceneNameOverride();
                GameManager.instance.OnFinishedSceneTransition += FinishedSceneTransitionHook;
            }

            internal void BeginSceneNameOverride() => SceneNameOverride = activeSceneWhenLoaded;

            internal static void EndSceneNameOverride() => SceneNameOverride = null;

            internal void FinishedSceneTransitionHook()
            {
                GameManager.instance.OnFinishedSceneTransition -= FinishedSceneTransitionHook;
                if (activeTransition == this) activeTransition = null;
                EndSceneNameOverride();
            }
        }
    }
}
