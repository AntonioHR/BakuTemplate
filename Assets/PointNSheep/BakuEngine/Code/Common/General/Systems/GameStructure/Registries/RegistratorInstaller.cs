using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Registries
{
	public class RegistratorInstaller<T> : Installer<bool, RegistratorInstaller<T>>
	{
		private readonly bool _optional;

		public RegistratorInstaller(bool optional)
		{
			_optional = optional;
		}

		public override void InstallBindings()
		{
			bool shouldInstall = !_optional || Container.HasBinding<IRegistry<T>>();
			if (!shouldInstall)
			{
				Debug.LogWarning($"Registrator Installer for {typeof(T).Name} is optional and there's no IRegistry binding. Skipping");
				return;
			}

			Container.Bind<LifetimeRegistrator<T>>().AsSingle().NonLazy();
		}
	}
}