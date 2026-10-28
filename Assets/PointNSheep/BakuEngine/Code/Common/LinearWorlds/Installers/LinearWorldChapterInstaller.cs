using PointNSheep.BakuEngine.GameStructure.Installers;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class LinearWorldChapterInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<LinearWorldChapterFlow>().AsSingle().NonLazy();
			Container.BindInterfacesAndSelfTo<LinearWorldNavigator>().AsSingle();
			Container.BindInterfacesAndSelfTo<DetourRunner>().AsSingle();
			Container.BindInterfacesAndSelfTo<LinearWorldInfo>().AsSingle();
			Container.BindInterfacesAndSelfTo<WorldNavigationState>().AsSingle();
			Container.Install<WorldNavigatorInstaller>();
		}
	}
}