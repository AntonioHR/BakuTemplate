using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Highlight
{
	[CreateAssetMenu(menuName = "BakuEngine/UI/Highlight Effects/Highlight Toggles")]
	public class UiHighlightTogglesEffect : UiHighlightEffect
	{
		public override void Apply(RectTransform targetRect)
		{
			var toggles = targetRect.GetComponent<UiHighlightsToggle>();
			toggles?.SetOn(true);
		}

		public override void Remove(RectTransform targetRect)
		{
			var toggles = targetRect.GetComponent<UiHighlightsToggle>();
			toggles?.SetOn(false);
		}
	}
}