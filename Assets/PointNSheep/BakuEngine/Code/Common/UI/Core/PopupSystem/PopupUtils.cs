using PointNSheep.BakuEngine.UI.MVC;
using Zenject;

namespace PointNSheep.BakuEngine.UI
{
	public static class PopupUtils
	{
		public static TViewController Spawn<TViewController, TView>() where TViewController: IViewController<TView> where TView : PopupView
		{
			return FindService().SpawnPopupView<TViewController, TView>();
		}
		public static TView SpawnSimplePopup<TView>() where TView : PopupView
		{
			return FindService().SpawnSimplePopupView<TView>();
		}

		private static PopupSpawnService FindService()
		{
			return ProjectContext.Instance.Container.Resolve<PopupSpawnService>();
		}
	}
}