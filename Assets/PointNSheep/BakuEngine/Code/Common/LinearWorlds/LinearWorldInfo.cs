using PointNSheep.BakuEngine.GameStructure.Data;
using UnityEngine;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class LinearWorldInfo : ILinearWorldFlowInfo
	{
		private readonly WorldNavigationState _state;
		private readonly ILinearWorld _world;

		public LinearWorldInfo(WorldNavigationState state, ILinearWorld world)
		{
			_state = state;
			_world = world;
		}

		public RoomId ActiveRoom
		{
			get
			{
				if (_state.ActiveDetour.HasValue)
					return _state.ActiveDetour.Value;
				else
				{
					Debug.Assert(_state.ActiveMainRoomIndex.HasValue, "_state.ActiveMainRoomIndex.HasValue");
					return _world.Rooms[_state.ActiveMainRoomIndex.Value].RoomId;
				}
			}
		}
		public int ActiveRoomIndex => _state.ActiveMainRoomIndex ?? 0;
		public RoomResult LastRoomResult => _state.LastRoomResult;
		public bool WasLastRoomDetour => _state.WasLastRoomDetour;
		public bool IsInDetour => _state.DetourReturnIndex != null;
		public bool StartedFromBeginning => _state.StartedFromBeginning;
		public bool IsLastRoom  => _state.ActiveMainRoomIndex == _world.Rooms.Count - 1;

		public bool IsDetourCompleted(RoomId detour)
		{
			return _state.CompletedDetours.Contains(detour);
		}
	}
}