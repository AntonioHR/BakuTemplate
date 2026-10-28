using PointNSheep.BakuEngine.Core.Persistence.Internal;
using PointNSheep.BakuEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Views
{
	public class SaveSlotPopupViewInstaller : PopupInstaller<SaveSlotPopupViewController, SaveSlotPopupView>
	{
		public override void InstallBindings()
		{
			base.InstallBindings();
			
			Container.DeclareSignal<SaveSlotSelectedSignal>();
			Container.DeclareSignal<SaveSlotDeleteRequestSignal>();

			Container.BindInterfacesAndSelfTo<SaveSlotDeleteRunner>().AsSingle().NonLazy();
		}
	}
}