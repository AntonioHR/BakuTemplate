using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public interface ILinearWorldFlowInfo
	{
		RoomResult LastRoomResult { get; }
		bool WasLastRoomDetour { get; }
		bool IsRoomARespawn => LastRoomResult == RoomResult.Fail;
		bool IsInDetour { get; }
		bool StartedFromBeginning { get; }
		bool IsLastRoom { get; }
		bool IsDetourCompleted(RoomId detour);
	}
}