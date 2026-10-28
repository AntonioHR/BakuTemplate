using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Utils
{
	public class LightColorToggle : BakuToggleBase
	{
		public bool multiplyByBase = true;
		public Color targetUp = Color.white;
		public Color targetDown = Color.black;
		public float transition = .25f;
		private Tween _tween;
		private Light2D _light;
		private Color _baseColor;

		protected override void Init(bool state)
		{
			_light = GetComponent<Light2D>();
			_baseColor = _light.color;
			_light.color = GetTarget(startingState);
		}
		
		protected override void Refresh(bool value)
		{
			if (_tween != null && _tween.IsActive())
			{
				_tween.Kill();
			}

			Color target = GetTarget(value);
			_tween = _light.DoColor(target, transition);
		}

		private Color GetTarget(bool value)
		{
			if(multiplyByBase)
				return _baseColor * (value ? targetUp : targetDown);
			else
				return value ? targetUp : targetDown;
		}
	}
}