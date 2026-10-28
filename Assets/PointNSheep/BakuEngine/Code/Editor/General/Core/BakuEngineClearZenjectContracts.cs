using System;
using System.Collections.Generic;
using ModestTree;
using PointNSheep.BakuEngine.Core.Initialization;
using PointNSheep.BakuEngine.Debugging;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Zenject;
using Zenject.Internal;

namespace PointNSheep.BakuEngine.Editor.Editor.Core
{
	[InitializeOnLoad]
	public class BakuEngineClearZenjectContracts
	{
		static BakuEngineClearZenjectContracts()
		{
			EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
		}

		static void OnPlayModeStateChanged(PlayModeStateChange state)
		{
			if (state == PlayModeStateChange.EnteredEditMode)
			{
				try
				{
					CloseAllDefaultContractScenes();
				}
				catch (Exception e)
				{
					EditorApplication.isPlaying = false;
					throw new ZenjectException(
						"Failure occurred when attempting to load default scene parent contracts!", e);
				}
			}
		}
		private static void CloseAllDefaultContractScenes()
		{
			var configs = Resources.LoadAll<DefaultSceneContractConfig>(DefaultSceneContractConfig.ResourcePath);

			foreach (var config in configs)
			{
				foreach (var info in config.DefaultContracts)
				{
					switch (info.Scene.TryGetScene(out var scene))
					{
						case BakuEngineEditorUtils.SceneState.Dirty:
							//Scene is modified, no changes
							continue;
						case BakuEngineEditorUtils.SceneState.Loaded:
						case BakuEngineEditorUtils.SceneState.Unloaded:
							EditorSceneManager.CloseScene(scene, true);
							break;
						case BakuEngineEditorUtils.SceneState.NotAdded:
							break;
						default:
							throw new ArgumentOutOfRangeException();
					}

					if (EditorSceneManager.sceneCount == 1)
					{
						Debug.Log("Only one scene left, shouldn't unload anymore");
						return;
					}
				}
			}
		}
		
	}
}