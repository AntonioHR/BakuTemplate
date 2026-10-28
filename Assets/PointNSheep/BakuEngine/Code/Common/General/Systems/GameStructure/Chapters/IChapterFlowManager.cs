using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public interface IChapterFlowManager
	{
		IChapterDefinition ActiveChapterDefinition { get; }

		Awaitable StartChapter(ChapterStartParams parameters);
		Awaitable ExitChapter(ChapterExitParameters parameters);
	}
}