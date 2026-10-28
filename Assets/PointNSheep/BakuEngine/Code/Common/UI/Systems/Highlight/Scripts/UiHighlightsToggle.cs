using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.UI.Highlight
{
	public class UiHighlightsToggle : MonoBehaviour
	{
		[SerializeReference]
		public IToggle[] toggles;
		
		public void SetOn(bool on)
		{
			foreach (var t in toggles)
			{
				t.SetOn(on);
			}
		}
	}
}