using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using UnityEngine.InputSystem.Utilities;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
	public class ControlSchemeListener : IDisposable, IControlSchemeSource
	{
		public event Action<ControlSchemeId> ControlSchemeChanged; 
		public ControlSchemeId ActiveControlScheme => _controlScheme.Value;
		
		private Observable<ControlSchemeId> _controlScheme;
        
		private ControlSchemeIdVar _controlSchemeVar;
		private GenericDictionary<string, ControlSchemeId> _idsTable;
		private IDisposable _evListener;
		private Timer _switchTimer = Timer.CreateWithInfiniteElapsed();
		private InputActionAsset _inputActionsAsset;
		private readonly InputUserService _userService;

		public ControlSchemeListener(InputUserService userService)
		{
			_userService = userService;
		}


		[Inject]
		private void Config(InputServiceConfigs configs)
		{
			_idsTable = configs.idsTable;
			_controlSchemeVar = configs.controlSchemeVar;
			_inputActionsAsset = configs.playerInputAsset;
		}


		//Lifecycle
		[Inject]
		private void Init()
		{
			Debug.Log("Initializing Control Scheme Listener");
			InputUser.onChange += InputUserOnChange;
			_controlScheme.AddListener(ObservableSchemeId_Changed);
			_evListener = InputSystem.onAnyButtonPress.Call(OnAnyButtonPressed);
		}

		public void Dispose()
		{
			InputUser.onChange -= InputUserOnChange;
			_evListener.Dispose();
			_controlScheme.RemoveListener(ObservableSchemeId_Changed);
		}
		//Event Listeners
		private void InputUserOnChange(InputUser user, InputUserChange change, InputDevice device)
		{
			Debug.Log("Input User On Change Triggered");
			if (change is InputUserChange.ControlSchemeChanged or InputUserChange.ControlsChanged)
			{
				if (user.controlScheme != null)
				{
					var name = user.controlScheme.Value.name;
					
					if (_idsTable.TryGetValue(name, out var scheme))
					{
						PnSDebugging.Log($"Control Scheme Changed to {name}/{scheme}");
						_controlScheme.Value = scheme;	
					}
					else
					{
						PnSDebugging.LogError($"Missing Control Scheme for Id {name}");
					}
				}
			}
		}
		private void OnAnyButtonPressed(InputControl control)
		{
			if(!_switchTimer.CountdownOver)
				return;
			var user = InputUser.all.First();
			// Debug.Log($"Button Pressed on device {control.device.description}: {control.displayName}");
			var device = control.device;
			var scheme = ResolveScheme(device);
			if (scheme != null)
			{
				_userService.PairDevice(device);
				if (scheme != user.controlScheme) {
					Debug.Log($"Activating control scheme {scheme.Value.name}");
					user.ActivateControlScheme(scheme.Value);
					_switchTimer = Timer.CreateWithCountdown(0.5f, Timer.TimeMode.Real);
					_userService.SetControlScheme(scheme.Value);
				}
			}
		}
		private void ObservableSchemeId_Changed(ControlSchemeId previousValue, ControlSchemeId newValue)
		{
			ControlSchemeChanged?.Invoke(newValue);
			_controlSchemeVar.Value = newValue;
		}
		//Helpers
		private InputControlScheme? ResolveScheme(InputDevice device)
		{
			var supported = InputSystem.actions.controlSchemes.Where(s => s.SupportsDevice(device)).ToList();
			if (supported.Any())
				return supported.First();
			else
			{
				return null;
			}
		}
	}
}