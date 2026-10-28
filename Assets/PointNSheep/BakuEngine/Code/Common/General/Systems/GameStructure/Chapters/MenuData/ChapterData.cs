using System.Collections.Generic;
using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class ChapterData
	{
		private readonly ChapterSaveData _save;
		public IChapterDefinition ChapterDefinition { get; }
		public IReadOnlyList<RoomData> RegularRoomData { get; }
		public IReadOnlyList<RoomData> DetourRoomData { get; }
		public IReadOnlyList<RoomData> AllRooms { get; }
		
		public bool Completed => _save.completed;
		public bool Unlocked => _save.unlocked;

		public ChapterData(IChapterDefinition chapterDefinition, ChapterSaveData save, List<RoomData> regularRoomData,
			List<RoomData> detourRoomData)
		{
			_save = save;
			RegularRoomData = regularRoomData;
			DetourRoomData = detourRoomData;
			ChapterDefinition = chapterDefinition;
			AllRooms = BuildJointRoomList();
		}

		private List<RoomData> BuildJointRoomList()
		{
			var result = new List<RoomData>(RegularRoomData);
			
			foreach (var detour in DetourRoomData)
			{
				var index = result.FindIndex(r => r == detour.DetourReturn);
				if (index != -1)
					result.Insert(index + 1, detour);
			}

			return result;
		}
	}
}