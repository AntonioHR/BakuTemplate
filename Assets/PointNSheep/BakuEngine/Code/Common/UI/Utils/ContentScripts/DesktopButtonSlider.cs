using System;
using System.Globalization;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.UI.Focus;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.UI
{
	public class DesktopButtonSlider : MonoBehaviour
	{
		public Button selectButton;
		public Slider slider;
		public InputActionReference[] returnActions;
		public TextMeshProUGUI valueText;
		public string valueFormat;
		private InputActionTrigger _trigger;
		private EventSystem _eventSystem;
		private FocusTarget _sliderFocusTarget;

		private void Start()
		{
			_eventSystem = EventSystem.current;
			_trigger = new InputActionTrigger(OnReturnTriggered, returnActions);
			_sliderFocusTarget = slider.GetComponent<FocusTarget>();
			selectButton.onClick.AddListener(FocusSlider);
			slider.onValueChanged.AddListener(RefreshText);
			RefreshText(slider.value);
		}

		private void RefreshText(float value)
		{
			if (valueText == null)
				return;
			if (string.IsNullOrEmpty(valueFormat))
				valueText.text = value.ToString(CultureInfo.InvariantCulture);
			else
				valueText.text = string.Format(valueFormat, slider.value);
		}

		private void OnDestroy()
		{
			_trigger?.Dispose();
		}

		private void OnReturnTriggered(InputAction.CallbackContext obj)
		{
			if (_eventSystem.currentSelectedGameObject == slider.gameObject)
			{
				_sliderFocusTarget.TryRemoveFocus();
			}
		}
		
		private void FocusSlider()
		{
			_sliderFocusTarget.TryFocus();
			// _eventSystem.SetSelectedGameObject(slider.gameObject);
		}
	}
}