using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.SceneLoading
{
	public class SceneTransitionCamera : MonoBehaviour
	{
		public Camera camera;
		[Inject]
		private ISceneLoader _sceneLoader;

		[Inject]
		private void Init()
		{
			_sceneLoader.MainSceneChanging += OnLoading;
			_sceneLoader.MainSceneChanged += OnLoadingFinished;
		}

		private void OnLoadingFinished()
		{
			camera.gameObject.SetActive(false);
		}

		private void OnLoading()
		{
			camera.gameObject.SetActive(true);
		}
	}
}