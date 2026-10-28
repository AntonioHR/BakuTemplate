using System;
using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Core;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	[ProjectService]
	public class DesktopCursorService : BakuService
	{
		public event Action LoadTriggered;
		public ActivationGate ShowCursorGate { get;  private set; } = new();
		
		public void TriggerLoadingPing()
		{
			LoadTriggered?.Invoke();	
		}
	}
}