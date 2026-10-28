using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Collectibles;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.GameStructure
{
	public class ChapterRoomsDataProvider
	{
		private readonly IChapterDefinition _activeChapter;
		private readonly SessionChaptersInfoService _chaptersInfoService;
		private readonly CollectibleService _collectibleService;

		private readonly Dictionary<string, IRoomDefinition> _roomsById;
		private RoomCodes _roomCodes;
		private int _chapterIndex;
		private readonly ICollectibleSet _collectibleSet;

		public ChapterRoomsDataProvider(IChapterDefinition activeChapter, SessionChaptersInfoService chaptersInfoService, CollectibleService collectibleService)
		{
			_activeChapter = activeChapter;
			_chaptersInfoService = chaptersInfoService;
			_collectibleService = collectibleService;
			_roomsById = _activeChapter.Rooms.Concat(_activeChapter.DetourRooms)
				.ToDictionary(r => r.RoomId.key);
			BuildRoomCodes();
			_collectibleSet = _collectibleService.GetSetFor(_activeChapter.CollectibleSetAsset);
		}

		private void BuildRoomCodes()
		{
			_chapterIndex = _chaptersInfoService.GetChapterIndex(_activeChapter);
			_roomCodes = new RoomCodes(_activeChapter);
		}

		public IRoomDefinition GetRoomDefinition(RoomId roomId)
		{
			return _roomsById[roomId.key];
		}
		public string GetRoomCode(RoomId roomId) => _roomCodes.GetChapterRoomCode(_chapterIndex, roomId.key);

		public bool? GetCollectibleStatus(RoomId roomId) => GetCollectibleStatus(GetRoomDefinition(roomId));

		public bool? GetCollectibleStatus(IRoomDefinition room)
		{
			if (string.IsNullOrEmpty(room.CollectibleId))
				return null;
			
			return _collectibleSet.IsCollected(room.CollectibleId);
		}

		public bool IsGameplayRoom(string roomId)
		{
			var room = _roomsById[roomId];
			return room != _activeChapter.StartingRoom && room.CanBeStartingPoint;
		}
	}
}
	