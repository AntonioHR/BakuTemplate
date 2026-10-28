using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class DesktopDropdown : TMP_Dropdown
	{
		public UnityEvent expanded;
		public UnityEvent collapsed;
		public const int canvasSortingOrder = 900;

		protected override GameObject CreateDropdownList(GameObject template) {
			GameObject list = base.CreateDropdownList(template);
			var canvas = list.GetComponent<Canvas>();
			if(canvas!= null)
				canvas.sortingOrder = canvasSortingOrder;
			expanded.Invoke();
			return list;
		}

		protected override void DestroyDropdownList(GameObject dropdownList) {
			base.DestroyDropdownList(dropdownList);
			collapsed.Invoke();
		}
	}
}