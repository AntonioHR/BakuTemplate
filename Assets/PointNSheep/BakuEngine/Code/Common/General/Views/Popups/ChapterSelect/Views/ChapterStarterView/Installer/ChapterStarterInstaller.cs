using PointNSheep.BakuEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.ChapterStarterView
{
	public class ChapterStarterInstaller : PopupInstaller<ChapterStarterViewController, ChapterStarterPopupView>
	{
		public override void InstallBindings()
		{
			base.InstallBindings();
			Container.DeclareSignal<StartChapterRequestedSignal>();
		}
	}
}