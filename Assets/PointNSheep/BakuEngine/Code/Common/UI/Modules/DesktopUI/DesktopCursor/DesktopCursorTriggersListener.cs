using PointNSheep.BakuEngine.Utils.General;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class DesktopCursorTriggersListener : MonoBehaviour
	{
		public PulseToggleTriggerComponent loadingPing;
		[Inject]
		private DesktopCursorService _desktopCursorService;
		
		private void Start()
		{
			_desktopCursorService.LoadTriggered += loadingPing.Ping;
		}

		private void OnDestroy()
		{
			_desktopCursorService.LoadTriggered -= loadingPing.Ping;
		}
	}
}