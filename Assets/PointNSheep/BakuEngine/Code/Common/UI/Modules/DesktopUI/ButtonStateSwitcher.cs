using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	[RequireComponent(typeof(DesktopButton))]
	public class ButtonStateSwitcher : StateSwitcher<ButtonState>
	{
		private DesktopButton _desktopButton;

		private void Awake()
		{
			_desktopButton = GetComponent<DesktopButton>();
			_desktopButton.State.AddListener(SetState);
			SetState(_desktopButton.State.Value);
		}

		private void OnDestroy()
		{
			if (_desktopButton != null)
			{
				_desktopButton.State.RemoveListener(SetState);
			}
		}
	}
}