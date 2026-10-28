namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class ChapterStartedEvent : ChapterEventBase
	{
		public ChapterStartParams Parameters { get; }
		public ChapterStartedEvent(ChapterStartParams parameters)
		{
			Parameters = parameters;
		}
	}
}