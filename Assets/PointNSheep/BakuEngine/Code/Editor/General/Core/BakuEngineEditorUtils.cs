using System.Collections.Generic;
using System.IO;
using System.Linq;
using ModestTree;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using Zenject.Internal;

namespace PointNSheep.BakuEngine.Editor.Editor.Core
{
	public static class BakuEngineEditorUtils
	{
		public enum SceneState { Dirty, Loaded, Unloaded, NotAdded }
		public static SceneState  TryGetScene(this SceneAsset tocheck, out Scene scene)
		{
			var path = AssetDatabase.GetAssetPath(tocheck);
			scene = default;

			var state = SceneState.NotAdded;

			for (int i = 0; i < EditorSceneManager.sceneCount; i++)
			{
				var s = EditorSceneManager.GetSceneAt(i);
				if (path == s.path)
				{
					state = s.isDirty ? SceneState.Dirty : (s.isLoaded ? SceneState.Loaded : SceneState.Unloaded);
					scene = s; 
					break;
				}
			}
			return state;
		}
		
		public static T FindObjectInAllScenes<T>() where T: Component
		{
			var decoratedSceneNames = new List<string>();

			for (int i = 0; i < EditorSceneManager.sceneCount; i++)
			{
				var scene = EditorSceneManager.GetSceneAt(i);

				var obj = FindObjectForScene<T>(scene);
				if (obj != null)
					return obj;
			}

			return null;
		}
		
		public static T FindObjectForScene<T>(Scene scene) where T:Component
		{
			if (!scene.isLoaded)
			{
				return null;
			}

			var sceneContexts = scene.GetRootGameObjects()
				.SelectMany(x => x.GetComponentsInChildren<T>()).ToList();

			if (sceneContexts.IsEmpty())
			{
				return null;
			}

			Assert.That(sceneContexts.Count == 1,
				$"Found multiple {typeof(T).Name} in scene '{{0}}'.  Expected a maximum of one.", scene.name);

			return sceneContexts[0];
		}


		public static string DirectoryFromPath(string path)
		{
			return Path.GetDirectoryName(path);
		}
	}
}