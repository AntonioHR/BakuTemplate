using System;

namespace PointNSheep.BakuEngine.Utils
{
	public class RequestHandle : IDisposable
	{
		private Action _callback;

		public RequestHandle(Action callback)
		{
			_callback = callback;
		}

		public void DisposeNoInvoke()
		{
			_callback = null;
		}
		public void Dispose()
		{
			_callback?.Invoke();
			_callback = null;
		}
	}
}