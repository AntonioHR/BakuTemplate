using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Rumble
{
	public class RumbleToggle : BakuToggleBase
	{
		[Inject]
		private RumbleService _rumbleService;
		public RumblePattern patternOverride;
		private RequestHandle _handle;

		protected override void Refresh(bool active)
		{
			if (active)
			{
				Debug.Assert(_handle == null);
				_rumbleService.BeginRumble(patternOverride, out _handle, loop: true);
			}
			else
			{
				ClearHandle();
			}
		}

		private void OnDestroy()
		{
			ClearHandle();
		}

		private void ClearHandle()
		{
			if (_handle != null)
			{
				_handle.Dispose();
				_handle = null;
			}
		}
	}
}