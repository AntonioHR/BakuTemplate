using UnityEngine;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.Focus
{
	public class OnFocusSelectFirstInteractableDirectChild : MonoBehaviour, IFocusTargetSubSelectionProvider
	{
		public GameObject group;
		public GameObject GetFocusSelection()
		{
			foreach (Transform child in group.transform)
			{
				if(child.gameObject.activeInHierarchy == false)
					continue;
				
				var sel = child.gameObject.GetComponent<Selectable>();
				if (sel != null && sel.interactable)
					return sel.gameObject;
			}
			return null;
		}
	}
}