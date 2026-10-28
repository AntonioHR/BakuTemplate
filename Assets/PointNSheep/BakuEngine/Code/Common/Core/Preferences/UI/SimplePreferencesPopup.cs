using PointNSheep.BakuEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	public class SimplePreferencesPopup : PopupView
	{
		[Inject]
		private PreferencesService _preferencesService;
		
		protected override void Cleanup()
		{
			base.Cleanup();
			_preferencesService.WriteToFile();
		}
	}
}