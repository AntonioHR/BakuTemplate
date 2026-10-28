using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.Tweens
{
	public class FlashFadeImageColor : FlashFadeGenericBase<Image> {

		public Color c0 = Color.white;
		public Color c1 = Color.red;
		protected override void Refresh(Image img, float value) {
			img.color = Color.Lerp(c0, c1, value);
		}
	}
}