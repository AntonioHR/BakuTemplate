using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	[Serializable]
	public abstract class PreferencesModule
	{
		public event Action Updated;
		
		public void OnUpdated()
		{
			Updated?.Invoke();
		}
		
	}
	[Serializable]
	public abstract class PreferencesModule<T> : PreferencesModule
	{
		public T value;
	}
}