using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Focus
{
	public static class FocusExtensions
	{
		public static bool IsInsideFocusTarget(this GameObject gameObject, FocusTarget focusTarget)
		{
			if (gameObject == null)
				return false;
			return gameObject.GetComponentInParent<FocusTarget>() == focusTarget;
		}
	}
}