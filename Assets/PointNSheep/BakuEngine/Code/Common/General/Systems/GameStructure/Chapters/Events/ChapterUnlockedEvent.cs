namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class ChapterUnlockedEvent : ChapterEventBase
	{
		public ChapterUnlockedEvent(ChapterUnlockedParams parameters)
		{
			Parameters = parameters;
		}

		public ChapterUnlockedParams Parameters { get; set; }
	}
	public class ChapterUnlockedParams
	{
		public ChapterUnlockedParams(IChapterDefinition chapterDefinition)
		{
			ChapterDefinition = chapterDefinition;
		}

		public IChapterDefinition ChapterDefinition { get; }
	}
}