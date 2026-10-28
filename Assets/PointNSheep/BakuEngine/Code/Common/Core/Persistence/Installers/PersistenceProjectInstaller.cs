using PointNSheep.BakuEngine.Core.Persistence.Internal;
using PointNSheep.BakuEngine.Core.Persistence.Signals;
using PointNSheep.BakuEngine.Core.Preferences;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.Installers
{
	public class PersistenceProjectInstaller : Installer
	{
		public override void InstallBindings()
		{
			//Readers
			Container.BindInterfacesAndSelfTo<SaveSlotContentReader>().AsSingle();
			Container.BindInterfacesAndSelfTo<PreferencesReader>().AsSingle();
			Container.BindInterfacesAndSelfTo<SaveAccountHeaderReader>().AsTransient();
			//Deleter
			Container.BindInterfacesAndSelfTo<SaveSlotDeleter>().AsTransient();
			//Writers
			Container.BindInterfacesAndSelfTo<SaveSlotHeaderWriter>().AsTransient();
			Container.BindInterfacesAndSelfTo<SaveAccountHeaderWriter>().AsTransient();
			Container.BindInterfacesAndSelfTo<SaveSlotContentWriter>().AsTransient();
			Container.BindInterfacesAndSelfTo<PreferencesWriter>().AsSingle();
			
			Container.BindInterfacesAndSelfTo<SaveFileNameBuilder>().AsTransient();
			Container.BindInterfacesAndSelfTo<EnsureSaveSlotCountAfterReadProcessor>().AsTransient();

			//Signals
			Container.DeclareSignal<SaveAccountsChangedSignal>();
		}
	}
}