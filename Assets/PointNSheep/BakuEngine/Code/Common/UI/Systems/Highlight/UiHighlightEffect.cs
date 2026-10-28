using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Highlight
{
	public abstract class UiHighlightEffect : ScriptableObject
	{
		public abstract void Apply(RectTransform targetRect);
		public abstract void Remove(RectTransform targetRect);
	}
}