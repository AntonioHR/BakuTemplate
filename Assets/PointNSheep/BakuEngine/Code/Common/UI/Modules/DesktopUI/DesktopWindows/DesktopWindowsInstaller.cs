using PointNSheep.BakuEngine.GameStructure.Registries;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class DesktopWindowsInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<SingleRegistry<IDesktopWindow>>().AsSingle();
			Container.BindInterfacesAndSelfTo<SingleRegistry<IDesktopDialogBox>>().AsSingle();
			Container.BindInterfacesAndSelfTo<DesktopWindowsController>().AsSingle();
		}
	}
}