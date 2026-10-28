using FMODUnity;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class ToggleSfx : SelectableSfx
	{
		public EventReference activateSfx;
		public EventReference deactivateSfx;
		
		private Toggle _toggle;

		protected override void OnAwake()
		{
			_toggle = GetComponent<Toggle>();
			_toggle.onValueChanged.AddListener(OnValueChanged);
		}


		private void OnDestroy()
		{
			_toggle.onValueChanged.RemoveListener(OnValueChanged);
		}
		
		#region Listener Methods
		private void OnValueChanged(bool value)
		{
			if (value)
			{	
				PlaySfx(activateSfx);
			}
			else
			{
				
				PlaySfx(deactivateSfx);
			}
		}
		#endregion
	}
}