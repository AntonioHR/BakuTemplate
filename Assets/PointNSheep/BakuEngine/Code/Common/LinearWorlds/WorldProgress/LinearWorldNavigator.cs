using System;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class LinearWorldNavigator : IRoomResultRegistrator
	{
		public event Action<RoomResult> ReceivedRoomResult;
		public event Action AdvancedToNextRoom;
		private readonly WorldNavigationState _state;
		private readonly ILinearWorld _world;
		private readonly IChapterDefinition _chapterDefinition;
		private readonly DetourRunner _detourResolver;

		public LinearWorldNavigator(WorldNavigationState state, ILinearWorld world, IChapterDefinition chapterDefinition, DetourRunner detourResolver,
		[InjectOptional(Id = RunFromIds.CurrentRoom)]IRoomDefinition currentRoomDefinition)
		{
			_state = state;
			_world = world;
			_chapterDefinition = chapterDefinition;
			_detourResolver = detourResolver;
			if(currentRoomDefinition != null)
				SetupStateFromInjectedRoom(currentRoomDefinition);
		}
		
		private void SetupStateFromInjectedRoom(IRoomDefinition currentRoomDefinition)
		{
			SetToRoom(currentRoomDefinition);
		}
		public void RegisterRoomResult(RoomResult result)
		{
			_state.LastRoomResult = result;
			ReceivedRoomResult?.Invoke(result);
		}
		public IRoomDefinition StartFromBeginning()
		{
			_state.ActiveMainRoomIndex = 0;
			return _world.Rooms[0];
		}

		public bool TryStartFromRegularRoom(RoomId roomId, out IRoomDefinition room)
		{
			room = null;
			var index = _chapterDefinition.GetRoomIndex(roomId);
			if (index == null)
				return false;
			
			room = _chapterDefinition.GetRoom(index.Value);
			SetToRoom(room);
			return true;
		}
		private void SetToRoom(IRoomDefinition room)
		{
			var index = _world.Rooms.FindIndex(r => r.RoomId == room.RoomId);
			Debug.Assert(index != -1, "room not found in world");
			_state.ActiveMainRoomIndex = index;
		}
		public WorldProgressStep AdvanceToNextStep()
		{
			if (_state.ActiveDetour != null)
			{
				var room = _detourResolver.CompleteDetour(out _state.ActiveMainRoomIndex);
				return WorldProgressStep.ToRoom(room, RoomChangeMethod.DetourComplete);

			} else if (_state.ActiveMainRoomIndex == null)
			{
				return WorldProgressStep.NoProgress();
			}
			else if (_state.ActiveMainRoomIndex.Value >= _world.Rooms.Count - 1)
			{
				return WorldProgressStep.ChapterComplete();
			}
			else
			{
				_state.ActiveMainRoomIndex = _state.ActiveMainRoomIndex.Value + 1;
				var room = _world.Rooms[_state.ActiveMainRoomIndex.Value];
				AdvancedToNextRoom?.Invoke();
				return WorldProgressStep.ToRoom(room, RoomChangeMethod.NextRoom);
			}
		}

	}
}