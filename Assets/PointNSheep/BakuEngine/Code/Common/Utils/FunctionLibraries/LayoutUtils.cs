using System;
using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Utils
{
	public static class LayoutUtils
	{
		public static void RefreshLayoutGroupsImmediateAndRecursive(this GameObject root)
		{
			foreach (var layoutGroup in root.GetComponentsInChildren<LayoutGroup>())
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(layoutGroup.GetComponent<RectTransform>());
			}
		}

		public static Navigation BuildExplicitDefaultNavigation(this Selectable sel, bool horizontal = true, bool vertical = true, bool forceAuto = true)
		{
			if (forceAuto)
			{
				sel.navigation = new Navigation()
				{
					mode = Navigation.Mode.Automatic
				};
			}
			return new Navigation()
			{
				mode = Navigation.Mode.Explicit,
				selectOnDown = vertical ? sel.FindSelectableOnDown() : null,
				selectOnUp = vertical ? sel.FindSelectableOnUp() : null,
				selectOnLeft = horizontal ? sel.FindSelectableOnLeft() : null,
				selectOnRight = horizontal ? sel.FindSelectableOnRight() : null,
			};
		}
		
		public static float GetHorizontalAnchorPoint(this TextAnchor layoutGroupChildAlignment)
		{
			switch (layoutGroupChildAlignment)
			{
				case TextAnchor.UpperLeft:
				case TextAnchor.MiddleLeft:
				case TextAnchor.LowerLeft:
					return 0;
				case TextAnchor.UpperCenter:
				case TextAnchor.MiddleCenter:
				case TextAnchor.LowerCenter:
					return 0.5f;
				case TextAnchor.UpperRight:
				case TextAnchor.MiddleRight:
				case TextAnchor.LowerRight:
					return 1;
				default:
					throw new ArgumentOutOfRangeException(nameof(layoutGroupChildAlignment), layoutGroupChildAlignment, null);
			}
		}
	}
}