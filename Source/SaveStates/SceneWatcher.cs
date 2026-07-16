using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.SceneManagement;
using USceneManager = UnityEngine.SceneManagement.SceneManager;

namespace DebugMod
{
    public static class SceneWatcher
    {
        private static List<LoadedSceneInfo> scenes = new List<LoadedSceneInfo>();
        public static ReadOnlyCollection<LoadedSceneInfo> LoadedScenes => scenes.AsReadOnly();

        private static bool initialized;

        private static void AddScene(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Single) scenes.Clear();
            string activeSceneName = mode == LoadSceneMode.Single
                ? scene.name
                : USceneManager.GetActiveScene().name;
            scenes.Add(new LoadedSceneInfo(scene.name, activeSceneName));
        }

        public static void Init()
        {
            if (initialized) return;
            initialized = true;
            scenes = new List<LoadedSceneInfo>();

            for (int i = 0; i < USceneManager.sceneCount; i++)
                AddScene(USceneManager.GetSceneAt(i), LoadSceneMode.Additive);

            USceneManager.sceneLoaded += SceneLoaded;
            USceneManager.sceneUnloaded += SceneUnloaded;
        }

        public static void Unload()
        {
            if (!initialized) return;
            initialized = false;

            USceneManager.sceneLoaded -= SceneLoaded;
            USceneManager.sceneUnloaded -= SceneUnloaded;

            foreach (LoadedSceneInfo scene in scenes) scene.UnloadHook();
            scenes.Clear();
        }

        private static void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            AddScene(scene, mode);
        }

        private static void SceneUnloaded(Scene scene)
        {
            int index = scenes.FindIndex(info => info.name == scene.name);
            if (index >= 0) scenes.RemoveAt(index);
        }

        public class LoadedSceneInfo
        {
            private static int counter;

            public readonly string name;
            public string activeSceneWhenLoaded { get; internal set; }
            public readonly int id;
            private bool hookLoaded;

            public LoadedSceneInfo(string name, string activeSceneName)
            {
                this.name = name;
                id = counter++;
                activeSceneWhenLoaded = activeSceneName;
            }

            public void LoadHook()
            {
                if (hookLoaded) return;
                hookLoaded = true;
                GameManager.instance.OnFinishedSceneTransition += FinishedSceneTransitionHook;
            }

            private void FinishedSceneTransitionHook()
            {
                UnloadHook();
            }

            internal void UnloadHook()
            {
                if (!hookLoaded) return;
                hookLoaded = false;
                if (GameManager.instance != null)
                    GameManager.instance.OnFinishedSceneTransition -= FinishedSceneTransitionHook;
            }

            public void UpdateSceneNameOverride()
            {
                GameManager.instance.sceneName = activeSceneWhenLoaded;
            }
        }
    }
}
