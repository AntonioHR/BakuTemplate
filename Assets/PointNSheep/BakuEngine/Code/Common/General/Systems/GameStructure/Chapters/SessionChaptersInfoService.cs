using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Core.Persistence;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;
using PointNSheep.BakuEngine.GameStructure.Data;
using UnityEngine;
using UnityEngine.Localization.Settings;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	// [SessionService]
	public class SessionChaptersInfoService : PersistentBakuService<StoryProgress>, IChapterProgressInfoProvider
	{
		private readonly List<IChapterDefinition> _chapters;

		public SessionChaptersInfoService(PersistentModuleParameters<StoryProgress> saveParams, IEnumerable<IChapterDefinition> chapters):base(saveParams)
		{
			_chapters = chapters.ToList();
		}

		public IEnumerable<ChapterSaveData> AllChaptersStates => _chapters.Select(GetChapterSaveData);
		public IEnumerable<(IChapterDefinition, ChapterSaveData)> AllChaptersWithStates => _chapters.Select((c)=>(c, GetChapterSaveData(c)));

		
		public IEnumerable<IChapterDefinition> UnlockedChapters  => _chapters.Where(IsChapterAvailable);
		public IEnumerable<IChapterDefinition> CompletedChapters  => _chapters.Where(IsChapterCompleted);
		public IEnumerable<IChapterDefinition> AllChapters  => _chapters;
		
		[Inject]
		private void Init()
		{
			Save.ChapterProgresses ??= new Dictionary<string, ChapterSaveData>();
		}

		public bool IsChapterAvailable(IChapterDefinition chapterDefinition)
		{
			if (Save.ChapterProgresses.TryGetValue(chapterDefinition.Id, out var data))
				return data.unlocked;
			else return false;
		}

		public bool IsChapterCompleted(IChapterDefinition chapterDefinition)
		{
			if (Save.ChapterProgresses.TryGetValue(chapterDefinition.Id, out var data))
				return data.completed;
			else return false;
		}
		public bool CheckRoomUnlocked(IChapterDefinition chapter, IRoomDefinition room)
		{
			if (Save.ChapterProgresses.TryGetValue(chapter.Id, out var data))
			{
				if (!data.unlocked)
					return false;
				
				int? roomIndex = chapter.GetRoomIndex(room);
				if (!roomIndex.HasValue)
					return false;
				int maxVisited = data.GetOrCreateModule<LinearWorldProgressSaveDataModule>().maxVisitedRoom;
				return roomIndex.Value >= maxVisited;
			}
			return false;
		}
		public int GetChapterIndex(IChapterDefinition chapterDefinition) => _chapters.IndexOf(chapterDefinition);

		public override StoryProgress GenerateSaveData()
		{
			return Save;
		}

		public ChapterSaveData GetChapterSaveData(IChapterDefinition chapter)
		{
			Debug.Assert(!string.IsNullOrEmpty(chapter.Id), "Chapter ID cannot be null or empty!");
			if (!Save.ChapterProgresses.ContainsKey(chapter.Id))
			{
				Save.ChapterProgresses.Add(chapter.Id, new ChapterSaveData());
			}

			return Save.ChapterProgresses[chapter.Id];
			
		}
		
		public IChapterDefinition GetFirstChapter() => _chapters.First();
		
		public IChapterDefinition GetNextOrLastChapter() => _chapters.LastOrDefault(IsChapterAvailable) ?? _chapters.Last();

		public IChapterDefinition GetChapterBefore(IChapterDefinition chapter)
		{
			var index = GetChapterIndex(chapter);
			if (index == 0) return null;
			return _chapters[GetChapterIndex(chapter) - 1];
		}
		public IChapterDefinition GetChapterAfter(IChapterDefinition chapter)
		{
			var index = GetChapterIndex(chapter);
			if (index == _chapters.Count - 1) return null;
			return _chapters[GetChapterIndex(chapter) + 1];
		}

		public string GetChapterTableEntryReference()
		{
			var chapter = GetNextOrLastChapter();
			var locString = chapter.HeaderInfo.Title;
			var entry = LocalizationSettings.StringDatabase.GetTableEntry(
				locString.TableReference, 
				locString.TableEntryReference
			);
			PnSDebugging.Log($"Finding Chapter Table Entry Reference for Chapter: {chapter.Id} -> {entry.Entry.SharedEntry.Key}");
			return entry.Entry.SharedEntry.Key;
		}

		public int MaxCompletedChapterIndex => _chapters.FindLastIndex(IsChapterCompleted);
		public int MaxUnlockedChapterIndex => _chapters.FindLastIndex(IsChapterAvailable);
		public IChapterDefinition LastChapter => _chapters.LastOrDefault();
		public bool CompletedLastChapter => IsChapterCompleted(LastChapter);

		public float GetStoryProgress() => (MaxCompletedChapterIndex + 1) / (float)_chapters.Count;
	}
}