using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class ShowDesktopCursorWhileEnabled : WhileEnabledToggle
	{
		[Inject]
		private DesktopCursorService _desktopCursorService;

		private GateHandle _token;

		protected override void ApplyValue(bool value)
		{
			PnSDebugging.Log($"Setting Desktop Cursor {value}", color: Color.sandyBrown, category: "DesktopCursor");
			if (value)
			{
				Debug.Assert(_token == null);
				_token = _desktopCursorService.ShowCursorGate.AcquireActivation();
			}
			else
			{
				Debug.Assert(_token != null);
				_token.Dispose();
				_token = null;
			}
			PnSDebugging.Log($"Desktop Cursor is active? {_desktopCursorService.ShowCursorGate.IsActive}", color: Color.sandyBrown, category: "DesktopCursor");
		}
	}
}