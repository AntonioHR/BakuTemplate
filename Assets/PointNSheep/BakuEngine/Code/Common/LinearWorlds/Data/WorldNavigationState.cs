using System.Collections.Generic;
using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class WorldNavigationState
	{
		public int? ActiveMainRoomIndex;
		public int? DetourReturnIndex;
		public RoomId? ActiveDetour;
		public RoomResult LastRoomResult;
		public RoomChangeMethod LastRoomChangeMethod;
		public readonly List<RoomId> CompletedDetours = new List<RoomId>();
		public bool StartedFromBeginning = false;

		public bool WasLastRoomDetour => LastRoomChangeMethod == RoomChangeMethod.DetourCancel ||
		                                 LastRoomChangeMethod == RoomChangeMethod.DetourComplete;
	}
}