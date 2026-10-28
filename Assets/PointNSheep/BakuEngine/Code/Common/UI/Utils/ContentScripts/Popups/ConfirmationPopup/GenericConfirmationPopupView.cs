using System;
using FMODUnity;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.UI
{
	public class GenericConfirmationPopupView : PopupView
	{
		public event Action<ConfirmationResult> OnResult;
        [SerializeField] private LocalizedString defaultOkText;
        [SerializeField] private LocalizedString defaultCancelText;
		[SerializeField] private TextMeshProUGUI title;
		[SerializeField] private TextMeshProUGUI content;
		[SerializeField] private Button confirmButton;
		[SerializeField] private Button cancelButton;
		[SerializeReference] private IToggle[] mouseInputToggles;
		[SerializeReference] private IToggle[] gamepadInputToggles;
		[FormerlySerializedAs("highlightCancelToggle")]
		[SerializeReference] private IToggle[] highlightConfirmToggle;
		[SerializeField] private EventReference cancelSfx;

		[Inject]
		private IControlSchemeSource _controlSchemeSource;
		
		private TextMeshProUGUI _okText;
		private TextMeshProUGUI _cancelText;

		private bool _firedResult;
		private Camera _cam;

		//Initialization
		public void Show(ConfirmationTextPreset preset, bool highlightConfirmButton)
		{
			this.title.text = preset.title;
			this.content.text = preset.content;
			_okText.text = !string.IsNullOrEmpty(preset.ok)? preset.ok : defaultOkText.GetLocalizedString();
			_cancelText.text = !string.IsNullOrEmpty(preset.cancel)? preset.cancel : defaultCancelText.GetLocalizedString();
			this.highlightConfirmToggle.SetAllTo(highlightConfirmButton);
		}
		//Lifetime
		private void Awake()
		{
			_cam = Camera.main;
			confirmButton.onClick.AddListener(Confirm);
			cancelButton.onClick.AddListener(Close);
			_cancelText = cancelButton.GetComponentInChildren<TextMeshProUGUI>();
			_okText = confirmButton.GetComponentInChildren<TextMeshProUGUI>();
		}

		[Inject]
		private void Init()
		{
			_controlSchemeSource.ControlSchemeChanged += OnControlSchemeChanged;
			OnControlSchemeChanged(_controlSchemeSource.ActiveControlScheme);
		}

		private void OnControlSchemeChanged(ControlSchemeId obj)
		{
			mouseInputToggles.SetAllTo(obj == ControlSchemeId.KeyboardMouse);
			gamepadInputToggles.SetAllTo(obj == ControlSchemeId.Gamepad);
		}

		protected override void Cleanup()
		{
			if(!_firedResult)
				OnCanceled();
			if(_controlSchemeSource != null)
				_controlSchemeSource.ControlSchemeChanged -= OnControlSchemeChanged;
		}
		//Helpers
		private void OnCanceled()
		{
			_firedResult = true;
			OnResult?.Invoke(ConfirmationResult.Cancel);
			RuntimeManager.PlayOneShot(cancelSfx, _cam.transform.position);
			//Don't auto close because cancel is called when closed
		}
		private void Confirm()
		{
			_firedResult = true;
			OnResult?.Invoke(ConfirmationResult.Confirm);
			Close();
		}
		
	}
}