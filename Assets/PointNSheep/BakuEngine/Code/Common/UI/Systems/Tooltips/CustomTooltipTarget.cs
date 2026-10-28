using PointNSheep.BakuEngine.UI.SelectionGroup;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Tooltips
{
	public class CustomTooltipTarget : MonoBehaviour, ITooltipTarget, ISelectionElement {
		
		[SerializeReference]
		private ITooltipInfo[] tooltipInfos;

		public ITooltipInfo[] GetTooltipInfos()
		{
			return tooltipInfos;
		}

		public RectTransform rectTransform => transform as RectTransform;
	}
}