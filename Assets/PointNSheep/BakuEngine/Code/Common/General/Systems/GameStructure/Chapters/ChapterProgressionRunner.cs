using System;
using System.Linq;
using PointNSheep.BakuEngine.Core.Persistence;
using PointNSheep.BakuEngine.Core.Persistence.Internal;
using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	//Session Context
	public class ChapterProgressionRunner : IDisposable
	{
		private readonly SessionChaptersInfoService _infoService;
		private readonly SignalBus _signalBus;
		private readonly GameSaver _gameSaver;

		public ChapterProgressionRunner(SignalBus signalBus, SessionChaptersInfoService infoService, GameSaver gameSaver)
		{
			_signalBus = signalBus;
			_infoService = infoService;
			_gameSaver = gameSaver;
		}

		[Inject]
		private void Init()
		{
			Debug.Log("Chapter Progression Runner Initialized");
			_signalBus.Subscribe<ChapterCompleteEvent>(OnChapterComplete);
			var firstChapter = _infoService.GetFirstChapter();
			_infoService.GetChapterSaveData(firstChapter).unlocked = true;
			_signalBus.Fire(new ChapterUnlockedEvent(new ChapterUnlockedParams(firstChapter)));
		}

		public void UnlockAll()
		{
			foreach (var (info, state) in _infoService.AllChaptersWithStates)
			{
				state.unlocked = true;
				state.UpdateModule<LinearWorldProgressSaveDataModule>((m) =>
				{
					m.maxVisitedRoom = info.RoomCount - 1;
					m.visitedDetours = info.DetourRooms.Select(r => r.RoomId.key).ToList();
				});
			}
		}

		public void Dispose()
		{
			_signalBus.Unsubscribe<ChapterCompleteEvent>(OnChapterComplete);
		}
		private void OnChapterComplete(ChapterCompleteEvent obj)
		{
			var state = _infoService.GetChapterSaveData(obj.Parameters.ChapterDefinition);
			state.completed = true;
			var next = _infoService.GetChapterAfter(obj.Parameters.ChapterDefinition);
			if (next != null)
			{
				var nextState = _infoService.GetChapterSaveData(next);
				if (nextState.unlocked == false)
				{
					nextState.unlocked = true;
					//In the future, consider changing this to a regular event
					_signalBus.Fire(new ChapterUnlockedEvent(new ChapterUnlockedParams(next)));
				}
			}
			_gameSaver.SaveGame();
		}
	}
}