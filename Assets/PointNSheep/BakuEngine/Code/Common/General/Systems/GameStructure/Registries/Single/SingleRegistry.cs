using System;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Registries
{
	public class SingleRegistry<T> : ISingleRegistry<T>
	{
		public event Action<T> CurrentChanged;
		public event Action<T, T> CurrentChangedFromTo;
		public T Current { get; private set; }
		public void Register(T value)
		{
			var previous = Current;
			PnSDebugging.Log($"Registering to Registry of {typeof(T).Name}");
			Current = value;
			CurrentChanged?.Invoke(Current);
			CurrentChangedFromTo?.Invoke(previous, Current);
		}

		public void Unregister(T runtime)
		{
			if (ReferenceEquals(runtime, Current))
			{
				var previous = Current;
				PnSDebugging.Log($"Unregistering to Registry of {typeof(T).Name}");
				Current = default;
				CurrentChanged?.Invoke(Current);
				CurrentChangedFromTo?.Invoke(previous, Current);
			} else {
				PnSDebugging.LogWarning($"Unregister was not called, Current value ({Current}) does not match unregistred value ({runtime})");
			}
		}
	}
}