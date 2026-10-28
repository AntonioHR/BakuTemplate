using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using PointNSheep.BakuEngine.UI.Tooltips;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	[RequireComponent(typeof(RectTransform))]
	public class DesktopButtonTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ITooltipTarget, ISelectionElement {
		[SerializeReference]
		private ITooltipInfo[] tooltipInfos;
		private SelectionGroup.SelectionGroup _selectionGroup;

		private void Awake()
		{
			_selectionGroup = GetComponentInParent<SelectionGroup.SelectionGroup>();
			if (_selectionGroup == null)
			{
				PnSDebugging.LogWarning($"No SelectionGroup found for {gameObject.name}", gameObject, category:"Tooltip");
				enabled = false;
			}
		}

		private void OnDisable()
		{
			if (_selectionGroup != null && ReferenceEquals(_selectionGroup.Selection, this))
			{
				_selectionGroup.OnItemDeselected(this);
			}
		}


		public void OnPointerEnter(PointerEventData eventData) {
			_selectionGroup.OnItemSelected(this);
		}

		public void OnPointerExit(PointerEventData eventData) {
			_selectionGroup.OnItemDeselected(this);
		}

		public ITooltipInfo[] GetTooltipInfos()
		{
			return tooltipInfos;
		}

		public RectTransform rectTransform => transform as RectTransform;
	}
}