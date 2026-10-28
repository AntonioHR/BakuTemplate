using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
	public class ToggleModularWithControlScheme : MonoBehaviour
	{
		[Inject]
		private ControlSchemeListener _listener;

		[SerializeReference]
		public IToggle[] toggles;
		
		[SerializeField]
		private ControlSchemeId targetControlScheme = ControlSchemeId.KeyboardMouse;
		
		[SerializeField]
		private bool invertLogic = false;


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
			
			bool shouldBeActive = currentScheme == targetControlScheme;
			
			if (invertLogic)
			{
				shouldBeActive = !shouldBeActive;
			}
			
			toggles.SetAllTo(shouldBeActive);
		}
	}
}