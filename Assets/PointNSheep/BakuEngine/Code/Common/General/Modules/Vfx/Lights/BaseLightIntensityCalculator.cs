using System;
using PointNSheep.BakuEngine.Lighting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace BakuEngine.Vfx
{
	public class BaseLightIntensityCalculator : IDisposable
	{
		private bool _disabled;
		private readonly Light2D _light;
		private readonly PresetBasedLight _presetLight;
		private float _baseLight;

		public float BaseLight => _baseLight;

		#region Initilization
		public static BaseLightIntensityCalculator Disabled()
		{
			return new BaseLightIntensityCalculator();
		}
		private BaseLightIntensityCalculator()
		{
			_disabled = true;
			Refresh();
		}
		public BaseLightIntensityCalculator(GameObject gameObject)
		{
			_light = gameObject.GetComponent<Light2D>();
			_presetLight = gameObject.GetComponent<PresetBasedLight>();
			if (_presetLight != null)
				_presetLight.PresetChanged += OnPresetChanged;
			Refresh();
		}
		#endregion

		#region public methods
		public void Refresh()
		{
			_baseLight = CalculateBaseLight();
		}
		public void Dispose()
		{
			if (_presetLight != null)
			{
				_presetLight.PresetChanged -= OnPresetChanged;
			}
		}
		#endregion
		
		#region Helpers and Callbacks
		private float CalculateBaseLight()
		{
			if (_disabled)
				return 1;
			if(_presetLight == null && _light != null)
				return _light.intensity;
			else if(_presetLight != null)
				return _presetLight.ActivePreset.intensity;

			return 0;
		}
		private void OnPresetChanged(LightPreset obj)
		{
			Refresh();
		}
		#endregion

	}
}