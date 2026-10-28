using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Debugging;

namespace PointNSheep.BakuEngine.ObjectStates
{
	public class ObjectStateService
	{
		private Blackboard _bb;

		public ObjectStateService(Blackboard bb = null)
		{
			this._bb = bb ?? new Blackboard();
		}

		public T GetValue<T>(string key) => _bb.GetValue<T>(key);
		public T GetValueOrCreateDefault<T>(string key, T defaultValue) => _bb.GetValueOrCreateDefault(key, defaultValue);
		public T GetValueOrCreateDefault<T>(string key, Func<T> defaultValueFunc) => _bb.GetValueOrCreateDefault(key, defaultValueFunc);
		public void SetValue<T>(string key, T value) => _bb.SetValue<T>(key, value);
	}
}