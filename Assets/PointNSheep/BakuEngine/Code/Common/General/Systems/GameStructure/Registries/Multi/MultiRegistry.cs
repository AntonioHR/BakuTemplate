using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Debugging;

namespace PointNSheep.BakuEngine.GameStructure.Registries
{
	public class MultiRegistry<T> : IMultiRegistry<T>
	{
		public event Action<T> OnItemAdded;
		public event Action<T> OnItemRemoved;
		
		public IEnumerable<T> CurrentItems => _currentItems.AsReadOnly();
		private readonly List<T> _currentItems = new List<T>();

		public void Register(T value)
		{
			PnSDebugging.Log($"Registering to Registry of {typeof(T).Name}");
			_currentItems.Add(value);
			OnItemAdded?.Invoke(value);
		}

		public void Unregister(T value)
		{
			PnSDebugging.Log($"Unregistering to Registry of {typeof(T).Name}");
			_currentItems.Remove(value);
			OnItemRemoved?.Invoke(value);
		}
	}
}