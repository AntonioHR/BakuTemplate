using System;
using PointNSheep.BakuEngine.UI.Labels;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Tooltips
{
	[Serializable]
	public class SingleTextTooltipRefresher : Refresher<ITooltipInfo>
	{
		public TextMeshProUGUI text;
		public Color colorTitle = Color.yellow;
		public Color colorContent = Color.white;
		public string separation = ": ";
		
		protected override void Refresh(ITooltipInfo target)
		{
			var title = target.Title;
			if(!string.IsNullOrEmpty(title))
				title = (target.Title + separation).WithColor(colorTitle);
			var content = (target.Content).WithColor(colorContent);
			text.text = title + content;
		}
	}
}