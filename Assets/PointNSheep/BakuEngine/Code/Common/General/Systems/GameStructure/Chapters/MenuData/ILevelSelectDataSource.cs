using System.Collections.Generic;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public interface ILevelSelectDataSource
	{
		IReadOnlyList<ChapterData> AllChapters { get; }
		void Refresh();
	}
}