using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.Views.ChapterSelect
{
	public class StartChapterRequestedSignal
	{
		public StartChapterRequestedSignal(IChapterDefinition chapterDefinition, IRoomDefinition startingRoom = null)
		{
			this.ChapterDefinition = chapterDefinition;
			this.StartingRoom = startingRoom;
		}

		public IRoomDefinition StartingRoom { get; private set; }

		public IChapterDefinition ChapterDefinition { get; private set; }
	}
}