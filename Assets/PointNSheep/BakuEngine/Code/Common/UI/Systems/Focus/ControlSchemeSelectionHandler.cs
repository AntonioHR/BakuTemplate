using System;
using System.Threading.Tasks;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace PointNSheep.BakuEngine.UI.Focus
{
	[RequireComponent(typeof(FocusTarget))]
	public class ControlSchemeSelectionHandler : MonoBehaviour, IFocusTargetReselectFilter
	{
		public bool reselectOnApplicationFocus = true;
		public bool disableReselectInOtherSchemes = true;
		public bool ignoreIfInsideFocus = true;
		public bool deselectOnWrongControlScheme = true;
		
		public ControlSchemeId schemeId = ControlSchemeId.Gamepad;
		
		
		private FocusTarget _focusTarget;
		private Observable<bool> _matches;
		[Inject]
		private IControlSchemeSource _controlSchemeSource;

		private string _objName;

		public bool DisableReselect => disableReselectInOtherSchemes && _controlSchemeSource.ActiveControlScheme != schemeId;
		private void Awake()
		{
			_focusTarget = GetComponent<FocusTarget>();
		}

		[Inject]
		private void Init()
		{
			_objName = gameObject.name;
			PnSDebugging.Log($"Subscribing to control changes on {_objName}",category:"ControlSchemeSelectionHandler");
		}

		private void Start()
		{
			_controlSchemeSource.ControlSchemeChanged += OnControlSchemeChanged;
			_matches.Value = _controlSchemeSource.ActiveControlScheme == schemeId;
		}

		private void OnDestroy()
		{
			PnSDebugging.Log($"Unsubscribing to control changes on {_objName}",category:"ControlSchemeSelectionHandler");
			_controlSchemeSource.ControlSchemeChanged -= OnControlSchemeChanged;
		}

		private void OnControlSchemeChanged(ControlSchemeId obj)
		{
			PnSDebugging.Assert(_focusTarget != null, $"{_objName} is not attached to a FocusTarget, or target is destroyed",category:"ControlSchemeSelectionHandler");
			if (!_matches.SetValue(_controlSchemeSource.ActiveControlScheme == schemeId)) return;
			
			if (_matches.Value)
			{
				TryReselectTrigger().FireAndForget();
			}
			else if(deselectOnWrongControlScheme)
			{
				TryDeselectTrigger();
			}
		}


		private void OnApplicationFocus(bool hasFocus)
		{
			if (hasFocus)
			{
				_matches.Value = _controlSchemeSource.ActiveControlScheme == schemeId;
				if (_matches.Value && reselectOnApplicationFocus)
				{
					TryReselectTrigger().FireAndForget();
				}
				
			}
		}

		private async Awaitable TryReselectTrigger()
		{
			await Awaitable.EndOfFrameAsync();
			
			if (!_focusTarget.IsFocused) return;
			
			var selection = EventSystem.current.currentSelectedGameObject;
			if (selection.IsInsideFocusTarget(_focusTarget) && ignoreIfInsideFocus) return;
			_focusTarget.Reselect();
		}
		private void TryDeselectTrigger()
		{
			if (!_focusTarget.IsFocused) return;
			var selection = EventSystem.current.currentSelectedGameObject;
			if (!selection.IsInsideFocusTarget(_focusTarget)) return;
			EventSystem.current.SetSelectedGameObject(null);
		}
	}
}