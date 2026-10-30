using Zenject;

namespace PointNSheep.BakuEngine.Collectibles
{
	public class CollectibleSystemsInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.Bind<ByChapterCollectibleSetValidator>().AsSingle();
		}
	}
}