using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public interface IChapterStartRunner
	{
		public event Action<ChapterStartedEvent> ChapterPrepared;
		public event Action<ChapterStartedEvent> ChapterStarted;
		Awaitable RunChapterStart(ChapterStartedEvent ev);
	}
}