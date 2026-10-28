using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class ToggleBakuToggleWithDesktopFocus : ScriptFor<BakuToggleBase>
	{
		[Inject]
		private DesktopWindowsController _controller;


		[Inject]
		private void Init()
		{
			_controller.DesktopFocused.AddListener(OnFocusChanged);
		}
		protected override void OnInit()
		{
			OnFocusChanged(_controller.DesktopFocused.Value);
		}

		private void OnFocusChanged(bool obj)
		{
			Target.SetState(obj);
		}

		private void OnDestroy()
		{
			if (_controller != null)
				_controller.DesktopFocused.RemoveListener(OnFocusChanged);
		}
	}
}