using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Core.Preferences;
using UnityEngine;

namespace PointNSheep.BakuEngine.Rumble
{
	public class RumblePreferencesRunner : PreferencesRunner<RumblePreferencesModule, RumblePreferences>
	{
		private readonly RumbleService _service;
		private GateHandle _handle;

		public RumblePreferencesRunner(RumbleService service)
		{
			_service = service;
		}

		protected override void Refresh(RumblePreferences value)
		{
			if (!value.rumbleEnabled)
			{
				Debug.Assert(_handle == null);
				_handle = _service.
					RumbleBlockGate.AcquireBlock();
			}
			else if(_handle != null)
			{
				_handle.Dispose();
				_handle = null;
			}
		}

		protected override RumblePreferences BuildNewData()
		{
			return new RumblePreferences();
		}
	}
}