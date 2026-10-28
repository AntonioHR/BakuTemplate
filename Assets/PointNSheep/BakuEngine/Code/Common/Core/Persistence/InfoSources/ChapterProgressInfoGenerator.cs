using PointNSheep.BakuEngine.Core.Persistence.Data.HeaderData;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace PointNSheep.BakuEngine.Core.Persistence
{
	public class ChapterProgressInfoGenerator : ISaveSlotInfoGenerator
	{
		private readonly IChapterProgressInfoProvider _chapterProgressInfoProvider;

		public ChapterProgressInfoGenerator(IChapterProgressInfoProvider chapterProgressInfoProvider)
		{
			_chapterProgressInfoProvider = chapterProgressInfoProvider;
		}

		public ISaveSlotInfoModule GenerateInfoModule()
		{
			return new ChaptersProgressInfoModule()
			{
				maxCompletedChapter = _chapterProgressInfoProvider.MaxCompletedChapterIndex
			};
		}

	}

	public interface IChapterProgressInfoProvider
	{
		int MaxCompletedChapterIndex { get; }
	}
}