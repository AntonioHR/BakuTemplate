namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class ChapterStartRequestedEvent : ChapterEventBase
	{
		public ChapterStartParams Parameters { get; }
		public ChapterStartRequestedEvent(ChapterStartParams parameters)
		{
			Parameters = parameters;
		}
	}
}