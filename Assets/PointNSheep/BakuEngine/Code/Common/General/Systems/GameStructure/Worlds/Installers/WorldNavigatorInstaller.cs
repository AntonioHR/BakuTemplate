using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Installers
{
	public class WorldNavigatorInstaller : Installer
	{
		public override void InstallBindings()
		{
			Debug.Log("Installing World");
			Container.BindInterfacesAndSelfTo<WorldNavigator>().AsSingle();
			Container.BindInterfacesAndSelfTo<SingleRegistry<IRoomRuntime>>().AsSingle();
			// Container.BindInterfacesAndSelfTo<SingleRegistry<IRoomTransitionsAnimator>>().AsSingle();
		}
	}
}