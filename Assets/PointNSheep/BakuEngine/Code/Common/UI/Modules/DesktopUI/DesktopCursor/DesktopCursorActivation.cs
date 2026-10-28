using System;
using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Input;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class DesktopCursorActivation : MonoBehaviour
	{
		[Inject]
		private DesktopCursorService _cursorService;
		[Inject]
		private ControlSchemeListener _listener;

		private bool _initialized;

		[Inject]
		private void Init()
		{
			_initialized = true;
			_cursorService.ShowCursorGate.Bind(OnCursorGateChanged);
			_listener.ControlSchemeChanged += OnControlSchemeChanged;
		}

		private void Start()
		{
			RefreshActive();
		}

		private void OnDestroy()
		{
			if(!_initialized)
				return;
			
			_cursorService.ShowCursorGate.RemoveBinding(OnCursorGateChanged);
			_listener.ControlSchemeChanged -= OnControlSchemeChanged;
		}
		

		private void OnCursorGateChanged(bool _)
		{
			RefreshActive();
		}

		private void OnControlSchemeChanged(ControlSchemeId obj)
		{
			RefreshActive();
		}

		private void RefreshActive()
		{
			gameObject.SetActive(_cursorService.ShowCursorGate.IsActive && _listener.ActiveControlScheme == ControlSchemeId.KeyboardMouse);
		}
	}
}