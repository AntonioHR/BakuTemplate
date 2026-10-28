using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;
using Zenject;

namespace PointNSheep.BakuEngine.Input
{
	public class UnpairChecker : IDisposable, ITickable
	{
		public event Action DisconnectTriggered;
		private Timer _unpairTimer;
		private readonly float _unpairTimerDuration;

		public UnpairChecker(float unpairTimerDuration = 5)
		{
			_unpairTimerDuration = unpairTimerDuration;
			Debug.Log("Created Unpair Checker");
		}

		//Lifetime
		[Inject]
		private void Init()
		{
			Debug.Log("Initialized Unpair Checker");
			InputUser.onChange += OnInputUserChange;
			_unpairTimer = Timer.CreateWithInfiniteElapsed();
		}
		public void Dispose()
		{
			InputUser.onChange -= OnInputUserChange;
		}
		void ITickable.Tick()
		{
			if (_unpairTimer.CountdownOver)
			{
				DisconnectTriggered?.Invoke();
				ResetDisconnectTrigger();
			}
		}
		//Helpers
		private void ResetDisconnectTrigger()
		{
			_unpairTimer = Timer.CreateWithInfiniteElapsed();
		}
		//Listeners
		private void OnInputUserChange(InputUser user, InputUserChange change, InputDevice device)
		{
			switch (change)
			{
				case InputUserChange.DeviceLost:
					_unpairTimer = Timer.CreateWithCountdown(_unpairTimerDuration, Timer.TimeMode.Real);
					break;
				case InputUserChange.DeviceRegained:
					//For now don't track individual devices for simplicity
					_unpairTimer = Timer.CreateWithInfiniteElapsed();
					break;
			}
		}
	}
}