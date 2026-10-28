using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class PlayerAimCapabilitiesInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<PlayerAimCapabilities>().AsSingle().NonLazy();
		}
	}
}