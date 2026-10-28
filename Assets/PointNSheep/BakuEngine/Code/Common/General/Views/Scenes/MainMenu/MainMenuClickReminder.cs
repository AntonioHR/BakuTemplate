using System;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.UI.DesktopUI;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Views.MainMenu
{
	public class MainMenuClickReminder : MonoBehaviour
	{
		public float showTime = 10;
		public BakuToggleBase[] reminderToggles;
		
		
		private readonly Timer _reminderTimer = Timer.CreateStopped();
		private Observable<bool> _showReminder;
		
		[Inject]
		private DesktopWindowsController _desktopWindowsController;
		[Inject]
		private IControlSchemeSource _controlSchemeSource;

		private void Start()
		{
			_desktopWindowsController.FocusedOnUI += OnAnyUiFocused;
			_reminderTimer.Restart();
			SetToggles(false);
		}

		private void OnDestroy()
		{
			_desktopWindowsController.FocusedOnUI -= OnAnyUiFocused;
		}

		private void Update()
		{
			SetShown(_reminderTimer.ElapsedSeconds > showTime && _controlSchemeSource.ActiveControlScheme == ControlSchemeId.KeyboardMouse);
		}

		private void OnAnyUiFocused()
		{
			_reminderTimer.ClearAndStop();
			SetShown(false);
			enabled = false;
		}

		private void SetShown(bool value)
		{
			if (_showReminder.SetValue(value))
			{
				SetToggles(value);
			}
		}

		private void SetToggles(bool value)
		{
			foreach (var t in reminderToggles)
			{
				t.SetState(value);
			}
		}
	}
}