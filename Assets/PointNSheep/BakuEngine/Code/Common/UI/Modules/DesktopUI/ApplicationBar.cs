using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.UI.SelectionMonitor;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class ApplicationBar : MonoBehaviour
	{
		public BakuToggleBase openToggle;
		public Button openButton;
		[Inject]
		private IControlSchemeSource _controlSchemeSource;
		[Inject]
		private DesktopWindowsController _windowsController;

		private FrameIntervalChecker _disableFrameGate = new FrameIntervalChecker(3, 0);
		private bool _inputDisabled;

		private void Start()
		{
			// Subscribe to the global selection monitor
			GlobalSelectionMonitor.Instance.SelectionChanged += HandleSelectionChanged;
			openButton.onClick.AddListener(ToggleOpen);
			_windowsController.FocusedOnUI += OnWindowFocused;
		}

		private void OnWindowFocused()
		{
			Close();
		}

		public void ToggleOpen()
		{
			if(_inputDisabled)
				return;
			
			_disableFrameGate.OnTriggered();
			PnSDebugging.Log($"Triggered Toggle Application Bar State: {openToggle.State}", category:"ApplicationBar", color:Color.blueViolet);
			openToggle.InvertState();
			if(_controlSchemeSource.ActiveControlScheme == ControlSchemeId.KeyboardMouse)
				EventSystem.current.SetSelectedGameObject(openButton.gameObject);
		}

		private void OnDestroy()
		{
			// Unsubscribe when destroyed to prevent memory leaks
			if (GlobalSelectionMonitor.Instance != null)
			{
				GlobalSelectionMonitor.Instance.SelectionChanged -= HandleSelectionChanged;
			}
			
			_windowsController.FocusedOnUI -= OnWindowFocused;
		}

		private void HandleSelectionChanged(GameObject selectedObject)
		{
			if(!_disableFrameGate.Available)
				return;
			bool isKeyboardMouse = _controlSchemeSource.ActiveControlScheme == ControlSchemeId.KeyboardMouse;
			bool clickedOutside = (selectedObject == null && isKeyboardMouse);
			bool somethingElseSelected = !IsChild(selectedObject); 
			if (clickedOutside || somethingElseSelected)
			{
				PnSDebugging.Log($"Closing for clicking at {selectedObject?.name}");
				Close();
			}
		}

		private bool IsChild(GameObject obj)
		{
			return obj != null && obj.GetComponentInParent<ApplicationBar>() == this;
		}

		public void Close()
		{
			_disableFrameGate.OnTriggered();
			PnSDebugging.Log($"Triggered Close Application Bar State: {openToggle.State}", category:"ApplicationBar", color:Color.blueViolet);
			openToggle.SetState(false);
		}

		public void DisableInput()
		{
			_inputDisabled = true;
		}
	}
}