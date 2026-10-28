using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI
{
	public class DesktopScrollbar : MonoBehaviour
	{
		public Button selectButton;
		public Scrollbar scrollbar;
		public InputActionReference[] returnActions;
		private InputActionTrigger _trigger;
		private EventSystem _eventSystem;

		private void Start()
		{
			_eventSystem = EventSystem.current;
			_trigger = new InputActionTrigger(OnReturnTriggered, returnActions);
			selectButton.onClick.AddListener(FocusOnScrollbar);
		}

		private void OnDestroy()
		{
			_trigger?.Dispose();
		}

		private void OnReturnTriggered(InputAction.CallbackContext obj)
		{
			if (_eventSystem.currentSelectedGameObject == scrollbar.gameObject)
			{
				_eventSystem.SetSelectedGameObject(selectButton.gameObject);
			}
		}
		
		private void FocusOnScrollbar()
		{
			_eventSystem.SetSelectedGameObject(scrollbar.gameObject);
		}
	}
}