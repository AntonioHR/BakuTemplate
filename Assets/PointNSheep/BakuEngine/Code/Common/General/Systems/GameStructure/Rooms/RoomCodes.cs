using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure
{
	public class RoomCodes
	{
		[Serializable]
		public class Settings
		{
			public string introCode = "I";
			public string endingCode = "E";
			public string detourCode = "C";
		}
		private readonly IChapterDefinition _chapter;
		private Dictionary<string, string> _table;
		private readonly Settings _settings;
		
		public string GetRoomCode(string roomId) => string.Format(_table[roomId], _settings.introCode, _settings.endingCode, _settings.detourCode);

		public string GetChapterRoomCode(int chapterIndex, string roomId) =>
			$"{chapterIndex + 1} - {GetRoomCode(roomId)}";

		public RoomCodes(IChapterDefinition chapter, Settings settings = null)
		{
			_chapter = chapter;
			_settings = settings ?? new Settings();
			BuildCodesTable();
		}

		private void BuildCodesTable()
		{
			_table = new Dictionary<string, string>();

			string introName = $"{{0}}";
			var first = _chapter.Rooms.First();
			_table.Add(first.RoomId, introName);
			
			foreach (var room in _chapter.Rooms.Skip(1))
			{
				if (!room.CanBeStartingPoint)
				{
					_table.Add(room.RoomId, introName);
				}
				else
				{
					break;
				}
			}

			int skip = _table.Count;
			int curr = 1;
			foreach (var room in _chapter.Rooms.Skip(skip))
			{
				if (!room.CanBeStartingPoint)
				{
					break;
				}
				_table.Add(room.RoomId, $"{curr}");
				curr++;
			}

			skip = _table.Count;

			foreach (var room in _chapter.Rooms.Skip(skip))
			{
				//Ending Rooms
				Debug.Assert(!room.CanBeStartingPoint);
				_table.Add(room.RoomId, $"{{1}}");
			}

			int currDetour = 1;
			foreach (var room in _chapter.DetourRooms)
			{
				//Ending Rooms
				_table.Add(room.RoomId, $"{{2}}{currDetour}");
				currDetour++;
			}
		}
	}
}