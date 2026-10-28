using System;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class PlayerAimCalculatorSelector : IDisposable
	{
		[Serializable]
		public class Parameters
		{
			[Header("Mouse")]
			public InputActionReference cursorRef;
			public MouseAimCalculator.Parameters mouseAimParameters;
			[Header("Gamepad - Stick")]
			public InputActionReference gamePadDirectionRef;
			public float gamepadAimDistance = 5f;
		}

		public Observable<AimCalculator> AimCalculator;

		private readonly IControlSchemeSource _controlSchemeSource;
		
		
		private MouseAimCalculator _mouseAim;
		private GamepadStickAimCalculator _gamepadStickAim;

		private readonly Transform _aimCenter;
		private readonly Parameters _parameters;

		public PlayerAimCalculatorSelector(IControlSchemeSource controlSchemeSource, Transform aimCenter,
			Parameters parameters)
		{
			_controlSchemeSource = controlSchemeSource;
			_aimCenter = aimCenter;
			_parameters = parameters;
			Init();
		}

		private void Init()
		{
			_controlSchemeSource.ControlSchemeChanged += OnControlSchemeChanged;
			
			_mouseAim = new MouseAimCalculator(_parameters.cursorRef, Camera.main, _aimCenter, _parameters.mouseAimParameters);
			_gamepadStickAim = new GamepadStickAimCalculator(_parameters.gamePadDirectionRef, _aimCenter,
				_parameters.gamepadAimDistance);
			Refresh();
		}

		public void Dispose()
		{
			_controlSchemeSource.ControlSchemeChanged -= OnControlSchemeChanged;
		}

		#region Event Handlers
		private void OnControlSchemeChanged(ControlSchemeId obj)
		{
			Refresh();
		}
		#endregion
		

		public void Tick()
		{
			AimCalculator.Value?.Tick();
		}
		private void Refresh()
		{
			switch (_controlSchemeSource.ActiveControlScheme)
			{
				case ControlSchemeId.Gamepad:
					SetCalculator(_gamepadStickAim);
					break;
				case ControlSchemeId.KeyboardMouse:
					SetCalculator(_mouseAim);
					break;
			}
		}

		private void SetCalculator(AimCalculator value)
		{
			if (AimCalculator.SetValue(value, out var prev))
			{
				var vec = prev?.ReadAimDirectionVector() ?? Vector2.right;
				prev?.OnDeactivated();
				value.OnActivated(vec);
			}
		}
	}
}