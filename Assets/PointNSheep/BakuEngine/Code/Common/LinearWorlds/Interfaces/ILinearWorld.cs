using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public interface ILinearWorld
	{
		public IReadOnlyList<IRoomDefinition> Rooms { get; }
		IReadOnlyList<IDetourRoomDefinition> DetourRooms { get; }

		IDetourRoomDefinition GetDetour(RoomId target)
		{
			return DetourRooms.FirstOrDefault(r => r.RoomId == target);
		}
	}
}