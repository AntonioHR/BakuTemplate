using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	public class OpenPreferencesTrigger : BakuTriggerBase
	{
		[Inject]
		private PopupSpawnService _popupSpawnService;
		[Inject]
		private DiContainer _container;

		protected override void OnTriggered()
		{
			_popupSpawnService.SpawnSimplePopupView<SimplePreferencesPopup>(_container);
		}
	}
}