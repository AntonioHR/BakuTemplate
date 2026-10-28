using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class SpriteFlipByAim : AngleControllableBehaviour {
		public enum FlipBehaviour
		{
			Regular,
			Invert,
			None
		}

		public FlipBehaviour xFlip = FlipBehaviour.Regular;
		public FlipBehaviour yFlip = FlipBehaviour.None;

		private SpriteRenderer _sr;

		private void Awake()
		{
			Init();
		}

		private void Init()
		{
			_sr = transform.GetComponent<SpriteRenderer>();
		}

		public override void SetAngle(float angle)
		{
			if (_sr == null)
			{
				Init();
			}
			
			bool horizontal = Mathf.Cos(angle * Mathf.Deg2Rad) >= 0;
			_sr.flipX = GetAxisFlip(xFlip, horizontal) ?? _sr.flipX;
			bool vertical = Mathf.Sin(angle * Mathf.Deg2Rad) >= 0;
			_sr.flipY = GetAxisFlip(yFlip, vertical) ?? _sr.flipY;
		}

		private bool? GetAxisFlip(FlipBehaviour flipBehaviour, bool flipValue)
		{
			switch (flipBehaviour)
			{
				case FlipBehaviour.Regular:
					return flipValue;
				case FlipBehaviour.Invert:
					return !flipValue;
				case FlipBehaviour.None:
					return null;
				default:
					throw new ArgumentOutOfRangeException(nameof(flipBehaviour), flipBehaviour, null);
			}
		}
	}
}