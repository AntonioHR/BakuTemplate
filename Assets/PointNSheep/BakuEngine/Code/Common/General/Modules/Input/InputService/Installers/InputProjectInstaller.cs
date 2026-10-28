using PointNSheep.BakuEngine.Debugging;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
	public class InputProjectInstaller : Installer
	{
		public override void InstallBindings()
		{
			PnSDebugging.Log("Binding", category:nameof(InputProjectInstaller));
			Container.BindInterfacesAndSelfTo<InputUserService>().AsSingle().NonLazy();
			Container.BindInterfacesAndSelfTo<UnpairChecker>().AsSingle().NonLazy();
			Container.BindInterfacesAndSelfTo<ActionMapSwitcher>().AsSingle().NonLazy();
			Container.BindInterfacesAndSelfTo<ControlSchemeListener>().AsSingle().NonLazy();
			Container.BindInterfacesAndSelfTo<InputDisplaySetProvider>().AsSingle().NonLazy();
			Container.BindInterfacesAndSelfTo<InputUserChangeLogs>().AsSingle().NonLazy();
		}
	}
}