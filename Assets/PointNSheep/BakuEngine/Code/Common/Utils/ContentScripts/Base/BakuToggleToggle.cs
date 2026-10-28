using System;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class BakuToggleToggle : IToggle
	{
		public bool invert = false;
		public BakuToggleBase[] targets;
		public BakuToggleBase[] targetsInverted;
		public void SetOn(bool value)
		{
			foreach (var t in targets)
			{
				t.SetState(value ^ invert);
			}
			
			foreach (var t in targetsInverted)
			{
				t.SetState(!value ^ invert);
			}
		}
	}
}