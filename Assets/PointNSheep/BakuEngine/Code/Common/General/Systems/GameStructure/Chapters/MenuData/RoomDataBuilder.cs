using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Collectibles;
using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;
using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public abstract class RoomDataBuilder<T> where T: RoomData
	{
		private Dictionary<string, int> _definitionIndices = new Dictionary<string, int>();
		private Dictionary<string, int> _displayIndices = new Dictionary<string, int>();

		public RoomDataBuilder(IChapterDefinition chapter, ChapterSaveData saveData, ICollectibleSet collectibles)
		{
			_chapter = chapter;
			_save =  saveData;
			_collectibles = collectibles;
			_progressSave = _save.GetOrCreateModule<LinearWorldProgressSaveDataModule>();
			Init();
		}

		private LinearWorldProgressSaveDataModule _progressSave;

		private readonly ChapterSaveData _save;
		private readonly ICollectibleSet _collectibles;
		private readonly IChapterDefinition _chapter;

		private HashSet<string> _visitedDetours;
		private HashSet<string> _completedDetours;

		private void Init()
		{
			_definitionIndices =
				_chapter.Rooms.Select((r, i) => (i, r.RoomId)).ToDictionary((t) => t.RoomId.key, t => t.i);
			_displayIndices = 
				_chapter.Rooms.Where(r=>r.CanBeStartingPoint).Select((r, i) => (i, r.RoomId)).ToDictionary((t) => t.RoomId.key, t => t.i);
			
			_visitedDetours = new HashSet<string>(_progressSave.visitedDetours);
			_completedDetours = new HashSet<string>(_progressSave.completedDetours);
		}




		public abstract T BuildRegularRoomData(IRoomDefinition roomDefinition);
		public abstract T BuildDetourRoomData(IRoomDefinition roomDefinition, List<RoomData> regularRoomData);

		protected int? GetDisplayIndex(string roomId)
		{
			if (_displayIndices.TryGetValue(roomId, out var index))
				return index;
			else return null;
		}

		protected bool? GetCollectibleState(IRoomDefinition roomDefinition)
		{
			if (string.IsNullOrEmpty(roomDefinition.CollectibleId))
				return null;
			else
			{
				return _collectibles.IsCollected(roomDefinition.CollectibleId);
			}
		}

		protected (bool visited, bool completed) GetState(string roomIdKey)
		{
			if (_definitionIndices.TryGetValue(roomIdKey, out var index))
			{
				return (_progressSave.maxVisitedRoom >= index, _progressSave.maxCompletedRoom >= index);
			}
			else
			{
				return(_visitedDetours.Contains(roomIdKey),_completedDetours.Contains(roomIdKey));
			}
		}

		protected int? GetDetourDisplayIndexFor(IRoomDefinition roomDefinition)
		{
			var asDetour = roomDefinition as IDetourRoomDefinition;

			if (asDetour == null)
				return null;

			if (string.IsNullOrEmpty(asDetour.DetourReturn))
				return null;

			if (_displayIndices.TryGetValue(asDetour.DetourReturn, out var index))
				return index;

			return null;
		}
	}
}