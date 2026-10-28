using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Debugging;

namespace PointNSheep.BakuEngine.Input
{
	public class FocusChecker : MonoSingleton<FocusChecker>
	{
		private bool? _hasUnityFocus;
		//System Focus is used until unity focus changes because unity focus is unreliable at app startup
		private bool _systemFocus;
		protected override Mode InstanceMode => Mode.Application;

		public bool AppIsFocused => _hasUnityFocus ?? _systemFocus;
		
		public void OnApplicationFocus(bool hasFocus)
		{
			_hasUnityFocus = hasFocus;
		}

		private void Start()
		{
			_systemFocus = ApplicationIsActivated();
		}

		private void Update()
		{
			if (_hasUnityFocus == null)
			{
				_systemFocus = ApplicationIsActivated();
			}
		}

		public static bool ApplicationIsActivated()
		{
			var activatedHandle = GetForegroundWindow();
			if (activatedHandle == IntPtr.Zero) {
				return false;       // No window is currently activated
			}

			var procId = Process.GetCurrentProcess().Id;
			int activeProcId;
			GetWindowThreadProcessId(activatedHandle, out activeProcId);

			return activeProcId == procId;
		}


		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		private static extern IntPtr GetForegroundWindow();

		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int GetWindowThreadProcessId(IntPtr handle, out int processId);

	}
}