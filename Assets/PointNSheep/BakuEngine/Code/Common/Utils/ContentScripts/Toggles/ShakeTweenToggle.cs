using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public class ShakeTweenToggle : BakuToggleBase
	{
		public Vector3 strength;
		public float period = 1;
		public int vibrato = 10;
		public float randomness;
		private Vector3 _baseLocalPos;
		private Tween _tween;

		protected override void Init(bool state)
		{
			_baseLocalPos = transform.localPosition;
		}
		
		protected override void Refresh(bool value)
		{
			if(value)
			{
				_tween = transform.DOShakePosition(period, strength, vibrato, randomness, fadeOut: false)
					.SetLoops(-1, LoopType.Restart);
			} else if (_tween != null && _tween.IsActive())
			{
				transform.localPosition = _baseLocalPos;
				_tween.Kill();
			}
		}
	}
}