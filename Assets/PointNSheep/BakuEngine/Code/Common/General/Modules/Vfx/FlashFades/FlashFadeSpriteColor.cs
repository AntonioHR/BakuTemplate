using UnityEngine;

namespace PointNSheep.Tweens
{
	public class FlashFadeSpriteColor : FlashFadeGenericBase<SpriteRenderer> {

		public Color c0 = Color.white;
		public Color c1 = Color.red;
		protected override void Refresh(SpriteRenderer sr, float value) {
			sr.color = Color.Lerp(c0, c1, value);
		}
	}
}