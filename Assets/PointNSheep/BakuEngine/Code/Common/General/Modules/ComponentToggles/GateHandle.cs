using System;

namespace PointNSheep.BakuEngine.ComponentToggles
{
	public class GateHandle : IDisposable
	{
		private IGateHandleTarget _gate;

		internal GateHandle(IGateHandleTarget gate)
		{
			_gate = gate;
		}

		public void Dispose()
		{
			_gate?.Release();
			_gate = null;
		}
	}
}