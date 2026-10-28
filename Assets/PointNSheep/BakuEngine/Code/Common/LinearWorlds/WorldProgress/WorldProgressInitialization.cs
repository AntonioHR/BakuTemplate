using System;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class WorldProgressInitialization
	{
		private readonly ChapterStartParams _evParameters;
		private readonly LinearWorldNavigator _navigator;
		private readonly DetourRunner _detourResolver;
		private readonly ILinearWorld _world;
		private readonly WorldNavigationState _linearWorldState;

		public WorldProgressInitialization(ChapterStartParams evParameters,
			LinearWorldNavigator navigator, DetourRunner detourResolver, ILinearWorld world, WorldNavigationState linearWorldState)
		{
			_evParameters = evParameters;
			_navigator = navigator;
			_detourResolver = detourResolver;
			_world = world;
			_linearWorldState = linearWorldState;
		}


		public IRoomDefinition Run()
		{
			//From beginning
			if (!_evParameters.StartingRoom.HasValue)
			{
				_linearWorldState.StartedFromBeginning = true;
				return _navigator.StartFromBeginning();
			}
			var startingRoom = _evParameters.StartingRoom.Value;

			//Regular Room
			if (_navigator.TryStartFromRegularRoom(startingRoom, out var regularRoom))
			{
				bool isFirstRoom = _world.Rooms.First().RoomId == regularRoom.RoomId;
				_linearWorldState.StartedFromBeginning = isFirstRoom;
				return regularRoom;
			}

			
			_linearWorldState.StartedFromBeginning = false;
			//Detour
			var detourRoom = _world.GetDetour(startingRoom);

			if (detourRoom != null)
			{
				return _detourResolver.StartDetour(startingRoom);
			}

			throw new Exception(
				$"Tried to start level in room with Id {_evParameters.StartingRoom.Value}, but that room was not found in the Chapter world.");
		}
	}
}