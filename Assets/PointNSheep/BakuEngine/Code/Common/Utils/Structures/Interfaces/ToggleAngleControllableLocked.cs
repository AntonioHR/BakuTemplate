using System;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class ToggleAngleControllableLocked : IToggle
	{
		public AngleControllableBehaviour[] targets;
		public AngleControllableBehaviour[] targetsInverted;
		public void SetOn(bool value)
		{
			foreach (var t in targets)
			{
				t.Locked = value;
			}

			foreach (var t in targetsInverted)
			{
				t.Locked = !value;
			}
		}
	}
}