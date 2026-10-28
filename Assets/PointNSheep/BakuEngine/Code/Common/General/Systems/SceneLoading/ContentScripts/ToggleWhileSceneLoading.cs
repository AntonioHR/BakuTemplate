using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.SceneLoading
{
	[RequireComponent(typeof(BakuToggleBase))]
	public class ToggleWhileSceneLoading : MonoBehaviour
	{
		private BakuToggleBase[] _toggles;
		[Inject]
		private ISceneLoader _sceneLoader;

		[Inject]
		private void Init()
		{
			_toggles = GetComponents<BakuToggleBase>();
			_sceneLoader.MainSceneChanging += OnLoading;
			_sceneLoader.MainSceneChanged += OnLoadingFinished;
		}

		private void OnLoadingFinished()
		{
			SetToggles(false);
		}

		private void OnLoading()
		{
			SetToggles(true);
		}

		private void SetToggles(bool value)
		{
			foreach (var t in _toggles)
			{
				t.SetState(value);
			}
		}
	}
}