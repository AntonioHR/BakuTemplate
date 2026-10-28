using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Collectibles;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public interface IChapterDefinition
	{
		public CollectibleSetAsset CollectibleSetAsset { get; }
		public IChapterHeaderInfo HeaderInfo { get; }
		IRoomDefinition StartingRoom { get; }
		int RoomCount { get; }
		string Id { get; }
		IReadOnlyList<IDetourRoomDefinition> DetourRooms { get; }
		IReadOnlyList<IRoomDefinition> Rooms { get; }
		IRoomDefinition GetRoom(int index);
		int? GetRoomIndex(IRoomDefinition room) => GetRoomIndex(room.RoomId);
		int? GetRoomIndex(RoomId room);

		IRoomDefinition GetRoomBySceneName(string sceneName)
		{
			return Rooms.FirstOrDefault(r => r.RoomScene.Name == sceneName) ?? StartingRoom;
		}
		int GetRoomIndexBySceneName(string sceneName)
		{
			return Rooms.FindIndex(r => r.RoomScene.Name == sceneName) ?? 0;
		}
	}
}