using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class DesktopButtonLoadingPing : MonoBehaviour
	{
		[InjectOptional]
		private DesktopCursorService _service;

		private DesktopButton _desktopButton;
		private Button _regularButton;

		private void Start()
		{
			_desktopButton = GetComponent<DesktopButton>();
			if(_desktopButton != null)
				_desktopButton.onClick.AddListener(TriggerLoadingPing);
			else
			{
				_regularButton = GetComponent<Button>();
				_regularButton.onClick.AddListener(TriggerLoadingPing);
			}
		}

		private void OnDestroy()
		{
			if(_desktopButton != null)
				_desktopButton.onClick.RemoveListener(TriggerLoadingPing);
			else if (_regularButton != null)
				_regularButton.onClick.RemoveListener(TriggerLoadingPing);
		}

		private void TriggerLoadingPing()
		{
			_service?.TriggerLoadingPing();
		}
	}
}