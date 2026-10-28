using FMODUnity;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class BasicButtonSfx : SelectableSfx, ISelectionGroupNotifiable
	{
		public EventReference clickSfx;
		
		private Button _button;
		private DesktopButton _buttonDesktop;

		protected override void OnAwake()
		{
			_button = GetComponent<Button>();
			_button.onClick.AddListener(OnClick);
			_buttonDesktop = _button as DesktopButton;

			if(_buttonDesktop != null)
				_buttonDesktop.State.AddListener(OnDesktopStateChanged);
			
		}
		private void OnDestroy()
		{
			_button.onClick.RemoveListener(OnClick);
			if(_buttonDesktop != null)
				_buttonDesktop.State.RemoveListener(OnDesktopStateChanged);
		}
		
		#region Listener Methods
		private void OnClick()
		{
			PlaySfx(clickSfx);
		}
		private void OnDesktopStateChanged(ButtonState state)
		{
			if(state == ButtonState.Selected)
			{
				PlaySfx(selectSfx);
			}
		}

		void ISelectionGroupNotifiable.OnItemSelected(ISelectionElement selEl)
		{
			PlaySelected();
		}
		void ISelectionGroupNotifiable.OnItemDeselected(ISelectionElement selEl)
		{
			//Do Nothing
		}
		#endregion

		public void PlaySelected()
		{
			PlaySfx(selectSfx);
		}

	}
}