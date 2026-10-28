using System;
using System.Threading.Tasks;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace PointNSheep.BakuEngine.SceneLoading
{
	[ProjectService]
	public class SceneLoader : BakuService, ISceneLoader, IInitializable
	{
		public event Action MainSceneChanging;
		public event Action MainSceneChanged;
		private string _currentMainScene;
		public void Initialize()
		{
			var scene = SceneUtils.GetBottomScene();
			SceneManager.SetActiveScene(scene);
			_currentMainScene = scene.name;
			Debug.Log($"Active Main Scene is {_currentMainScene}");
		}
		public async Awaitable LoadMainScene(string targetScene)
		{        
			PnSDebugging.Log($"Loading Main Scene:{targetScene}", category: nameof(SceneLoader));
			if (string.IsNullOrEmpty(targetScene))
				throw new ArgumentException("Scene name is null or empty.");
			
			
			var previousMainScene = _currentMainScene;
			MainSceneChanging?.Invoke();
			var loadMode = LoadSceneMode.Additive;
			if (!string.IsNullOrEmpty(previousMainScene) && (SceneManager.loadedSceneCount > 1))
				await Unload(previousMainScene);
			else if(_currentMainScene != null)
			{
				loadMode = LoadSceneMode.Single;
			}
			
			_currentMainScene = targetScene;
			await Load(targetScene, loadMode);

			var scene = SceneUtils.FindActiveScene(_currentMainScene);
			Debug.Assert(scene.HasValue);
			SceneManager.SetActiveScene(scene.Value);
			MainSceneChanged?.Invoke();

		}

		public async Awaitable UnloadCurrentMainScene()
		{
			PnSDebugging.Log($"Unloading Main Scene:{_currentMainScene}", category: nameof(SceneLoader));
			if (string.IsNullOrEmpty(_currentMainScene))
			{
				Debug.LogWarning($"Main Scene is {_currentMainScene}, ignoring");
				return;
			}

			await Unload(_currentMainScene);

			_currentMainScene = null;
		}

		public async Awaitable LoadExtraScene(string targetScene)
		{
			PnSDebugging.Log($"Loading Extra Scene {targetScene}", category:nameof(SceneLoader));
			if (SceneUtils.IsSceneActive(targetScene))
			{
				PnSDebugging.LogWarning($"Scene {targetScene} is already loaded. Ignoring", category:nameof(SceneLoader));
				return;
			}

			await Load(targetScene);
		}

		public async Awaitable UnloadExtraScene(string targetScene)
		{
			PnSDebugging.Log($"Unloading Extra Scene {targetScene}", category:nameof(SceneLoader));
			if (!SceneUtils.IsSceneActive(targetScene))
			{
				throw new Exception($"Scene {targetScene} is not loaded");
				return;
			}

			await Unload(targetScene);
		}
		

		private async Awaitable Load(string scene, LoadSceneMode mode = LoadSceneMode.Additive)
		{
			try
			{
				Debug.Assert(scene != null);
				await SceneManager.LoadSceneAsync(scene, mode);
			}
			catch (Exception e)
			{
				Debug.LogError(e);
				throw;
			}
		}
		private async Awaitable Unload(string scenePath)
		{
			try
			{
				Debug.Assert(scenePath != null);    
				var scene = SceneUtils.FindActiveScene(scenePath);
				if (!scene.HasValue)
				{
					throw new Exception($"Scene {scenePath} is not loaded");
				}

				await UnloadBySceneObject(scene.Value);
			}
			catch (Exception e)
			{
				Debug.LogError(e);
				throw;
			}
		}
		private async Awaitable UnloadBySceneObject(Scene scene)
		{
			try
			{
				if (!scene.isLoaded)
				{
					PnSDebugging.LogWarning($"Scene {scene.name} is not loaded, skipping unload", category: nameof(SceneLoader));
					return;
				}
        
				var asyncOperation = SceneManager.UnloadSceneAsync(scene);
				if (asyncOperation == null)
				{
					PnSDebugging.LogError($"SceneManager.UnloadSceneAsync returned null for scene: {scene.name}", category: nameof(SceneLoader));
					return;
				}
        
				await asyncOperation;
			}
			catch (Exception e)
			{
				Debug.LogError(e);
				throw;
			}
		}

	}
}