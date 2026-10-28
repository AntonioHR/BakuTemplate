using UnityEngine;

namespace PointNSheep.Tweens
{
	public class FlashFadeSpriteColorLerp : FlashFadeGenericBase<SpriteRenderer>
	{

		public Color c0;
		public Color c1;
		protected override void Refresh(SpriteRenderer r, float value) {
			r.color = Color.Lerp(c0, c1, value);
		}
	}
}