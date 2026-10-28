using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class SpriteSizeFillScaler : IScaler {
		public SpriteRenderer target;
		public RectTransform.Axis axis = RectTransform.Axis.Horizontal;
		public float minSize = 0;
		public float maxSize = 1;
		public void Refresh(float value) {
			float size = Mathf.Lerp(minSize, maxSize, value);
			if (axis == RectTransform.Axis.Horizontal)
			{
				target.size = target.size.WithX(size);
			}
			else
			{
				target.size = target.size.WithY(size);
			}
		}
	}
}