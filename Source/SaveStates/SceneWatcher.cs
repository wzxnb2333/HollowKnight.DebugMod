using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;
using USceneManager = UnityEngine.SceneManagement.SceneManager;

namespace DebugMod
{
    public static class SceneWatcher
    {
        private static List<LoadedSceneInfo> scenes = new List<LoadedSceneInfo>();
        public static ReadOnlyCollection<LoadedSceneInfo> LoadedScenes => scenes.AsReadOnly();

        private static Dictionary<Scene, int> scenesWithManager = new Dictionary<Scene, int>();
        private static bool initialized;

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
            initialized = true;
            scenesWithManager = new Dictionary<Scene, int>();
            scenes = new List<LoadedSceneInfo>();

            for (int i = 0; i < USceneManager.sceneCount; i++)
                AddScene(USceneManager.GetSceneAt(i), LoadSceneMode.Additive, false);
            
            USceneManager.sceneLoaded += SceneLoaded;
            On.SceneManager.Start += SceneManagerStarted;
            USceneManager.sceneUnloaded += SceneUnloaded;
        }

        public static void Unload()
        {
            if (!initialized) return;
            initialized = false;

            USceneManager.sceneLoaded -= SceneLoaded;
            On.SceneManager.Start -= SceneManagerStarted;
            USceneManager.sceneUnloaded -= SceneUnloaded;

            foreach (LoadedSceneInfo scene in scenes) scene.UnloadHook();
            scenes.Clear();
            scenesWithManager.Clear();
        }

        private static void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            AddScene(scene, mode);
        }

        private static void SceneManagerStarted(On.SceneManager.orig_Start orig, global::SceneManager self)
        {
            orig(self);

            if (!scenesWithManager.ContainsKey(self.gameObject.scene)) return;

            int id = scenesWithManager[self.gameObject.scene];
            LoadedSceneInfo loadedScene = scenes.FirstOrDefault(info => info.id == id);
            scenesWithManager.Remove(self.gameObject.scene);

            if (loadedScene != null) loadedScene.activeSceneWhenLoaded = GameManager.instance.sceneName;
        }

        private static void SceneUnloaded(Scene scene)
        {
            int index = scenes.FindIndex(info => info.name == scene.name);
            if (index >= 0) scenes.RemoveAt(index);
            scenesWithManager.Remove(scene);
        }
        
        public class LoadedSceneInfo
        {
            private static int counter = 0;
            
            public readonly string name;
            public string activeSceneWhenLoaded { get; internal set; }
            public readonly int id;
            private bool hookLoaded;

            public LoadedSceneInfo(string name, string activeSceneName)
            {
                this.name = name;
                this.id = counter++;
                this.activeSceneWhenLoaded = activeSceneName;
            }

            public void LoadHook()
            {
                if (hookLoaded) return;
                hookLoaded = true;
                On.GameManager.UpdateSceneName += UpdateSceneNameOverride;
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
                On.GameManager.UpdateSceneName -= UpdateSceneNameOverride;
            }

            public void UpdateSceneNameOverride(On.GameManager.orig_UpdateSceneName orig, GameManager self)
            {
                self.sceneName = activeSceneWhenLoaded;
            }
        }
    }
}
