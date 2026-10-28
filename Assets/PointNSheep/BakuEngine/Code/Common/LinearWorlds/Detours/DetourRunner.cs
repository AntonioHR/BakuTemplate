using System;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class DetourRunner
	{
		public event Action<IDetourRoomDefinition> DetourStarted;
		public event Action<IDetourRoomDefinition> DetourExited;
		public event Action<IDetourRoomDefinition> DetourCompleted;
		private readonly WorldNavigationState _state;
		private readonly ILinearWorld _world;

		public DetourRunner(WorldNavigationState state, ILinearWorld world)
		{
			_state = state;
			_world = world;
		}

		public IRoomDefinition StartDetour(RoomId target)
		{
			var detour = _world.GetDetour(target);
			var index = _world.Rooms.FindIndex(r => r.RoomId == detour.DetourReturn);
			Debug.Assert(index != -1, "target room not found in world");
			_state.DetourReturnIndex = index;
			_state.ActiveDetour = target;
			DetourStarted?.Invoke(detour);
			return detour;
		}
		public IRoomDefinition CancelDetour()
		{
			System.Diagnostics.Debug.Assert(_state.DetourReturnIndex != null, "_state.DetourReturnIndex != null");
			var result = _world.Rooms[_state.DetourReturnIndex.Value];
			ExitDetour();
			return result;
		}

		private void ExitDetour()
		{
			System.Diagnostics.Debug.Assert(_state.ActiveDetour != null, "_state.ActiveDetour != null");
			var detour = _world.GetDetour(_state.ActiveDetour.Value);
			_state.DetourReturnIndex = null;
			_state.ActiveDetour = null;
			DetourExited?.Invoke(detour);
		}

		public IRoomDefinition CompleteDetour(out int? returnIndex)
		{
			Debug.Assert(_state.DetourReturnIndex != null, "_state.DetourReturnIndex != null");
			System.Diagnostics.Debug.Assert(_state.ActiveDetour != null, "_state.ActiveDetour != null");
			var result = _world.Rooms[_state.DetourReturnIndex.Value];
			_state.CompletedDetours.Add(_state.ActiveDetour.Value);
			returnIndex = _state.DetourReturnIndex.Value;
			DetourCompleted?.Invoke(_world.GetDetour(_state.ActiveDetour.Value));
			ExitDetour();
			return result;
		}
	}
}