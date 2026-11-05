using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace PointNSheep.BakuEngine.Core
{
	public static class ContextUtils
	{
		private static SceneContextRegistry _registry;

		public static SceneContext FindSceneContext(this Scene scene)
		{
			_registry = Registry;

			return _registry.GetSceneContextForScene(scene);
		}

		private static SceneContextRegistry Registry
		{
			get
			{
				_registry ??= ProjectContext.Instance.Container.Resolve<SceneContextRegistry>();
				Debug.Assert(_registry != null, "SceneContextRegistry is not registered.");
				return _registry;
			}
		}
	}
}