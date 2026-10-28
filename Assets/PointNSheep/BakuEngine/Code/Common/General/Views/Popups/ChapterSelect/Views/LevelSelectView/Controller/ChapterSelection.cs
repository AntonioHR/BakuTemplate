using System.Collections.Generic;
using PointNSheep.BakuEngine.GameStructure.Chapters;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	public class ChapterSelection
	{
		private int _currentChapterIndex;
		private readonly List<ChapterData> _validChapters;

		public ChapterSelection(List<ChapterData> validChapters)
		{
			_validChapters = validChapters;
			_currentChapterIndex = _validChapters.FindLastIndex(c => c.Unlocked);
		}

		public ChapterData Selection => _validChapters[_currentChapterIndex];

		public void OnSelectionChanged(IChapterDefinition chapter)
		{
			_currentChapterIndex = _validChapters.FindIndex(vm => vm.ChapterDefinition == chapter);
		}
		public IChapterDefinition FindNextUnlockedChapter()
		{
			return FindByOffset(+1);
		}

		public IChapterDefinition FindPreviousUnlockedChapter()
		{
			return FindByOffset(-1);
		}

		private IChapterDefinition FindByOffset(int offset)
		{
			int targetIndex = (_validChapters.Count + _currentChapterIndex + offset) % _validChapters.Count;
			return _validChapters[targetIndex].ChapterDefinition;
		}
	}
}