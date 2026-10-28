using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class RectTransformPercentScaler : IScaler
	{
		public RectTransform parent;
		public RectTransform[] targets;
		public RectTransform.Axis axis = RectTransform.Axis.Horizontal;
		public float baseSize = 12.5f;
		public float endPadding = 12.5f;
		public void Refresh(float value) {
			var maxSize = parent.rect.width - endPadding;
			var targetSize = Mathf.Lerp(baseSize, maxSize, value);
			foreach (var t in targets) {
				t.SetSizeWithCurrentAnchors(axis, targetSize);
			}
		}
	}
}