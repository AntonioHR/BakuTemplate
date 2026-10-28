using System;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class LayoutInvertToggle : IToggle
	{
		public bool invert;
		public HorizontalOrVerticalLayoutGroup target;
		public void SetOn(bool value)
		{
			target.reverseArrangement = value ^ invert;
		}
	}
}