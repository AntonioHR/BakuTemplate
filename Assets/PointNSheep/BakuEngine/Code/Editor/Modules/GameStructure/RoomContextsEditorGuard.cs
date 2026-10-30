using System.Linq;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.GameStructure.Installers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PointNSheep.BakuEngine.Editor.Editor.Modules.GameStructure
{
    [InitializeOnLoad]
    public static class RoomContextsEditorGuard
    {
        private static BakuEngineEditorConfigs _configs;

        static RoomContextsEditorGuard()
        {
            // EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode)
                return;

            //Need to be a room scene to do any checks
            if (Object.FindAnyObjectByType<RoomContextInstaller>() == null)
                return;

            var configs = LoadConfigs();
            if (configs == null || string.IsNullOrEmpty(configs.chapterContextScene)
                || string.IsNullOrEmpty(configs.sessionContextScene) && configs.chaptersEnabled)
            {
                Debug.LogError(
                    "BakuEngineConfigs not found or Chapter Context scene name not set."
                );
                EditorApplication.isPlaying = false;
                return;
            }

            if (IsGameContextLoaded(configs.chapterContextScene) && IsGameContextLoaded(configs.sessionContextScene))
                return;

            var activeScene = SceneManager.GetActiveScene();
            if (!IsRoomScene(activeScene))
                return;

            bool cancel = EditorUtility.DisplayDialog(
                "GameContext Required",
                "This scene requires the GameContext scenes to be loaded additively.\n\n Do this in BakuEngine/Load Context Scenes",
                "Cancel Play",
                "Play Anyway"
            );

            if (cancel)
            {
                EditorApplication.isPlaying = false;
                return;
            }
        }

        [MenuItem("BakuEngine/Scenes/Add Contexts for Room")]
        public static async void LoadGameContexts()
        {
            var configs = LoadConfigs();
            var activeScene = SceneManager.GetActiveScene();
            var sceneChapter = EditorSceneManager.OpenScene(
                configs.chapterContextScene,
                OpenSceneMode.Additive
            );
            var sceneSession = EditorSceneManager.OpenScene(
                configs.sessionContextScene,
                OpenSceneMode.Additive
            );
            EditorSceneManager.MoveSceneBefore(sceneChapter, activeScene);
            EditorSceneManager.MoveSceneBefore(sceneSession, sceneChapter);
            
        }

        private static BakuEngineEditorConfigs LoadConfigs()
        {
            if (_configs == null)
                _configs = Resources.LoadAll<BakuEngineEditorConfigs>("BakuConfigs").FirstOrDefault();

            return _configs;
        }

        private static bool IsGameContextLoaded(string sceneName)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (SceneManager.GetSceneAt(i).path == sceneName)
                    return true;
            }
            return false;
        }

        private static bool IsRoomScene(Scene scene)
        {
            // Replace this with a better heuristic later if you want
            var findObject = Object.FindAnyObjectByType<RoomContextInstaller>();
            return findObject != null && findObject.gameObject.scene == scene;
        }

        private static string GetScenePath(string sceneName)
        {
            var guids = AssetDatabase.FindAssets($"{sceneName} t:Scene");
            if (guids.Length == 0)
                throw new System.Exception($"Scene '{sceneName}' not found.");

            return AssetDatabase.GUIDToAssetPath(guids[0]);
        }
    }
}