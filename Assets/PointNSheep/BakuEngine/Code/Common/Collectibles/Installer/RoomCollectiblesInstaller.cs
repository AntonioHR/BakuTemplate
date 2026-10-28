using Zenject;

namespace PointNSheep.BakuEngine.Collectibles
{
	public class RoomCollectiblesInstaller : Installer<PickupCommitStrategy, RoomCollectiblesInstaller>
	{
		private readonly PickupCommitStrategy _commitStrategy;

		public RoomCollectiblesInstaller(PickupCommitStrategy commitStrategy)
		{
			_commitStrategy = commitStrategy;
		}

		public override void InstallBindings()
		{
			Container.Bind<PickupCommitStrategy>().FromInstance(_commitStrategy).AsSingle().WhenInjectedInto<RoomPickupHandler>();
			Container.Bind<RoomPickupHandler>().AsSingle();
		}
	}
}