using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Internal;
using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class ChapterSystemsInitializer : IDisposable
	{
		private readonly IGameSaver _gameSaver;
		private readonly SessionChaptersInfoService _infoService;
		private readonly IEnumerable<IChapterSystem> _systems;
		private readonly IChapterDefinition _chapter;

		public ChapterSystemsInitializer(IEnumerable<IChapterSystem> systems, SessionChaptersInfoService infoService, IGameSaver gameSaver, IChapterDefinition chapter)
		{
			_systems = systems;
			_infoService = infoService;
			_gameSaver = gameSaver;
			_chapter = chapter;
		}

		[Inject]
		public void Init()
		{
			_gameSaver.WillSaveGame += CommitSaveData;
			
			var saveData = GetSaveData();
			foreach (var system in _systems)
			{
				system.Initialize(saveData);
			}
		}

		public void Dispose()
		{
			_gameSaver.WillSaveGame -= CommitSaveData;

			CommitSaveData();
		}

		private void CommitSaveData()
		{
			var save = GetSaveData();

			foreach (var system in _systems)
			{
				system.CommitDataToSave(save);
			}
		}

		private ChapterSaveData GetSaveData()
		{
			return _infoService.GetChapterSaveData(_chapter);
		}
	}
}