using System;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public abstract class StateEffectBase
	{
		public abstract void Refresh(Enum state);
		public abstract void Populate<T>() where T : Enum;
	}
}