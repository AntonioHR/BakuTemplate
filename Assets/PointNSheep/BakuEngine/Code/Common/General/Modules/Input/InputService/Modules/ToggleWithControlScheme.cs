using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
	public class ToggleWithControlScheme : MonoBehaviour
	{
		[Inject]
		private ControlSchemeListener _listener;

		public BakuToggleBase toggle;
		
		[SerializeField]
		private ControlSchemeId targetControlScheme = ControlSchemeId.KeyboardMouse;
		
		[SerializeField]
		private bool invertLogic = false;

		private void Awake()
		{
			if (toggle == null)
			{
				toggle = GetComponent<BakuToggleBase>();
			}
		}

		private void Start()
		{
			UpdateToggleState(_listener.ActiveControlScheme);
		}

		[Inject]
		private void Initialize()
		{
			_listener.ControlSchemeChanged += OnControlSchemeChanged;
		}

		private void OnDestroy()
		{
			if (_listener != null)
			{
				_listener.ControlSchemeChanged -= OnControlSchemeChanged;
			}
		}

		private void OnControlSchemeChanged(ControlSchemeId newControlScheme)
		{
			UpdateToggleState(newControlScheme);
		}

		private void UpdateToggleState(ControlSchemeId currentScheme)
		{
			if (toggle == null) return;
			
			bool shouldBeActive = currentScheme == targetControlScheme;
			
			if (invertLogic)
			{
				shouldBeActive = !shouldBeActive;
			}
			
			toggle.SetState(shouldBeActive);
		}
	}
}