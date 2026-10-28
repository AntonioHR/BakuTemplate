using System;
using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.TimeManipulation;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class ToggleAimCursorOnPause : IDisposable
	{
		private readonly PauseService _pauseService;
		private readonly PlayerAimCapabilities _capabilities;
		
		private GateHandle _blockHandle;

		public ToggleAimCursorOnPause(PauseService pauseService, PlayerAimCapabilities capabilities)
		{
			_pauseService = pauseService;
			_capabilities = capabilities;
		}

		[Inject]
		private void Init()
		{
			_pauseService.PauseStateChanged += OnPauseStateChanged;
			OnPauseStateChanged(_pauseService.IsPaused);
		}
		public void Dispose()
		{
			_pauseService.PauseStateChanged -= OnPauseStateChanged;
		}

		private void OnPauseStateChanged(bool paused)
		{
			if (paused)
				_blockHandle = _capabilities.ShowAimCursor.AcquireBlock();
			else
				_blockHandle?.Dispose();
		}
	}
	
	
	public class DisableAimCursorOnRoomConcluded : IDisposable
	{
		private readonly PlayerAimCapabilities _capabilities;
		
		private GateHandle _blockHandle;
		private readonly IRoomRuntime _roomRuntime;

		public DisableAimCursorOnRoomConcluded(PlayerAimCapabilities capabilities, IRoomRuntime roomRuntime)
		{
			_roomRuntime = roomRuntime;
			_capabilities = capabilities;
		}

		[Inject]
		private void Init()
		{
			_roomRuntime.RoomResultRegistered += OnRoomResult;
			Debug.Assert(!_roomRuntime.HasResult);
		}

		private void OnRoomResult(RoomResult obj)
		{
			_blockHandle = _capabilities.ShowAimCursor.AcquireBlock();
		}


		public void Dispose()
		{
			//Clearing is not needed because capabilities are per room
		}
	}
}