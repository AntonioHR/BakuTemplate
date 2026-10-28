using System;
using System.Collections.Generic;

namespace PointNSheep.BakuEngine.GameStructure.Registries
{
	public interface IMultiRegistry<T> : IRegistry<T>
	{
		event Action<T> OnItemAdded;
		event Action<T> OnItemRemoved;
		IEnumerable<T> CurrentItems { get; }
	}
}