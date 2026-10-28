using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class BasicChapterStartRunner : IChapterStartRunner
	{
		private IWorldNavigator _worldNavigator;

		public BasicChapterStartRunner(IWorldNavigator worldNavigator)
		{
			_worldNavigator = worldNavigator;
		}

		public event Action<ChapterStartedEvent> ChapterPrepared;
		public event Action<ChapterStartedEvent> ChapterStarted;

		public async Awaitable RunChapterStart(ChapterStartedEvent ev)
		{
			ChapterPrepared?.Invoke(ev);
			await _worldNavigator.GoToRoom(ev.Parameters.ChapterDefinition.StartingRoom);
			ChapterStarted?.Invoke(ev);
		}
	}
}