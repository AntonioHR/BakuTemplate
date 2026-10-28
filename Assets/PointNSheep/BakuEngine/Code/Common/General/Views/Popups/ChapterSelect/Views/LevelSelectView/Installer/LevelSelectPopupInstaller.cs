using PointNSheep.BakuEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	public class LevelSelectPopupInstaller : PopupInstaller<LevelSelectViewController, LevelSelectPopupView>
	{
		public override void InstallBindings()
		{
			base.InstallBindings();
			
			Container.Bind<ChapterRoomPanelController>().AsSingle();
			Container.Bind<SwitchChapterOnInput>().AsSingle().NonLazy();
			Container.Bind<ChapterPanelView>().FromComponentInHierarchy().AsSingle();
			DeclareSignals();
			
		}

		private void DeclareSignals()
		{
			Container.DeclareSignal<StartChapterRequestedSignal>();
			Container.DeclareSignal<RoomSelectionSubmitSignal>();
			Container.DeclareSignal<LevelSelectCloseSignal>();
		}
	}
}
