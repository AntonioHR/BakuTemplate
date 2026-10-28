using System;
using PointNSheep.BakuEngine.Debugging;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Registries
{
	public class LifetimeRegistrator<T> : IDisposable
	{
		private readonly IRegistry<T> _registry;
		private readonly T _instance;

		public LifetimeRegistrator(IRegistry<T> registry, T instance)
		{
			_registry = registry;
			_instance = instance;
		}

		[Inject]
		private void Inject()
		{
			PnSDebugging.Log($"Registered {typeof(T)}: {_instance}", category: "Registry");
			_registry.Register(_instance);
		}
		public void Dispose()
		{
			PnSDebugging.Log($"Unregistered {typeof(T)}: {_instance}", category: "Registry");
			_registry.Unregister(_instance);
		}
	}
}