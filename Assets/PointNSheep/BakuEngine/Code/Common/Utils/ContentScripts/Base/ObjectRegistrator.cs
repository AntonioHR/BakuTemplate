using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Utils
{
	public abstract class ObjectRegistrator<T> : MonoBehaviour
	{
		[Inject]
		private IRegistry<T> _registry;
		private T _object;

		public abstract T GetObject();

		[Inject]
		private void Init()
		{
			_object = GetObject();
			_registry.Register(_object);
		}

		private void OnDestroy()
		{
			_registry.Unregister(_object);
		}
	}
}