using FMODUnity;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class SliderSfx : SelectableSfx, ISelectionGroupNotifiable
	{
		public EventReference valueChangeSfx;

		public float sliderSfxInterval = .25f;

		private IntervalTimer _intervalTimer;
		
		private Slider _slider;


		protected override void OnAwake()
		{
			_intervalTimer = IntervalTimer.CreateAvailable(sliderSfxInterval, true);
			_slider = GetComponent<Slider>();
			_slider.onValueChanged.AddListener(OnValueChanged);
		}

		private void OnDestroy()
		{
			_slider.onValueChanged.RemoveListener(OnValueChanged);
		}
		
		#region Listener Methods
		private void OnValueChanged(float arg0)
		{
			if(_intervalTimer.Check())
				PlaySfx(valueChangeSfx);
		}
		public void OnItemSelected(ISelectionElement selEl)
		{
			PlaySfx(selectSfx);
		}
		public void OnItemDeselected(ISelectionElement selEl)
		{
			//Do Nothing
		}
		#endregion
	}
}