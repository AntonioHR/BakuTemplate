using System.IO;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.CoreScenes;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Installers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PointNSheep.BakuEngine.Editor.Editor.Core
{
	public static class BakuEngineMenus
	{
		[MenuItem("BakuEngine/ShowSaveFiles")]
		private static void ShowSaveFiles()
		{
			var path = Application.persistentDataPath;

			if (!Directory.Exists(path))
			{
				Debug.LogWarning($"Persistent data path does not exist:\n{path}");
				return;
			}

			EditorUtility.RevealInFinder(path);
		}

		//Don't have any easy way to find Chapter Select scene anymore
		 // [MenuItem("BakuEngine/Scenes/ChapterSelect")]
		 // private static void OpenChapterSelect()
		 // {
		 // 	var sessionFlowInstaller = BakuConfigs.FindByResource<SessionContextScriptableObjectInstaller>();
		 // 	var sessionConfigs = BakuConfigs.FindByResource<SessionLifecycleConfigs>();
		 // 	EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
		 // 	EditorSceneManager.OpenScene(sessionConfigs.sessionContextScene, OpenSceneMode.Single);
		 // 	EditorSceneManager.OpenScene(chapterConfigs.chapterSelectScene, OpenSceneMode.Additive);
		 // }
		
		[MenuItem("BakuEngine/Scenes/Main Menu")]
		private static void OpenMainMenu()
		{
			var coreSceneConfigs = BakuConfigs.FindByResource<CoreScenesConfigs>();
			EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
			EditorSceneManager.OpenScene(coreSceneConfigs.mainMenuScene.Path, OpenSceneMode.Single);
		}
		[MenuItem("BakuEngine/Scenes/Room Contexts")]
		private static void OpenRoomContext()
		{
			var coreSceneConfigs = BakuConfigs.FindByResource<CoreScenesConfigs>();
			var chapterConfigs = BakuConfigs.FindByResource<ChapterFlowConfigs>();
			EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
			EditorSceneManager.OpenScene(coreSceneConfigs.sessionContextScene.Path, OpenSceneMode.Single);
			EditorSceneManager.OpenScene(chapterConfigs.chapterContextScene, OpenSceneMode.Additive);
		}
	}
}