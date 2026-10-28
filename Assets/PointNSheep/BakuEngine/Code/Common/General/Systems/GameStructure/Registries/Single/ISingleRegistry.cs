using System;

namespace PointNSheep.BakuEngine.GameStructure.Registries
{
	public interface ISingleRegistry<T> : IRegistry<T>
	{
		public event Action<T> CurrentChanged;
		public event Action<T, T> CurrentChangedFromTo;
		T Current { get; }
	}
}