using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.Rumble
{
	public class RumbleInstance : IDisposable
	{
		public Gamepad Gamepad;
		public float EndTime;
		public bool Loop;
		public RumblePattern Pattern;
		public float StartTime;
		public RequestHandle Handle;
		public void Dispose()
		{
			Handle.DisposeNoInvoke();
		}
	}
}