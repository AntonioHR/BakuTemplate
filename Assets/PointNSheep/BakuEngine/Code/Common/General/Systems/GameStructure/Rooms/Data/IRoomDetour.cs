using PointNSheep.BakuEngine.LinearWorlds;

namespace PointNSheep.BakuEngine.GameStructure.Data
{
	public interface IRoomDetour
	{
		void TryEnterDetour(DetourPortal detour, RoomId roomId);
		void TryCancelDetour();
	}
}