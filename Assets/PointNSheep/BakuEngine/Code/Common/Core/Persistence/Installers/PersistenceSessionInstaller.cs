using PointNSheep.BakuEngine.Core.Persistence.Internal;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.Installers
{
	public class PersistenceSessionInstaller : Installer
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<GameSaver>().AsSingle();
			Container.BindInterfacesAndSelfTo<AddModuleDataSaveSlotProcessor>().AsTransient();
		}
	}
}