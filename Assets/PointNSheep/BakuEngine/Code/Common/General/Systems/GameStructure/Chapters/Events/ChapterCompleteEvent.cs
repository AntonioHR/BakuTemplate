namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class ChapterCompleteEvent : ChapterEventBase
	{
		public ChapterCompleteEvent(ChapterCompleteParams parameters)
		{
			Parameters = parameters;
		}

		public ChapterCompleteParams Parameters { get; set; }
	}

	public class ChapterCompleteParams
	{
		public ChapterCompleteParams(IChapterDefinition chapterDefinition)
		{
			ChapterDefinition = chapterDefinition;
		}

		public IChapterDefinition ChapterDefinition { get; }
	}

}