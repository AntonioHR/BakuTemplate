using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Utils
{
	public class LightFadeToggle : BakuToggleBase
	{
		public float targetUpMultiplier = 1;
		public float targetDownMultiplier = 0;
		public float transition = .25f;
		private Tween _tween;
		private Light2D _light;
		private float _baseIntensity;

		protected override void Init(bool state)
		{
			_light = GetComponent<Light2D>();
			_baseIntensity = _light.intensity;
			Debug.Assert(_baseIntensity > 0, this);
			_light.intensity = GetTarget(startingState);
		}
		
		protected override void Refresh(bool value)
		{
			if (_tween != null && _tween.IsActive())
			{
				_tween.Kill();
			}

			float target = GetTarget(value);
			_tween = _light.DoIntensity(target, transition);
		}

		private float GetTarget(bool value)
		{
			return _baseIntensity * (value ? targetUpMultiplier : targetDownMultiplier);
		}
	}
}