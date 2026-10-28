using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.Focus
{
	public class OnFocusSelectFromInsideGroup : MonoBehaviour, IFocusTargetSubSelectionProvider
	{
		public GameObject group;
		public GameObject GetFocusSelection()
		{
			return group.GetComponentInChildren<Selectable>()?.gameObject;
		}
	}
}