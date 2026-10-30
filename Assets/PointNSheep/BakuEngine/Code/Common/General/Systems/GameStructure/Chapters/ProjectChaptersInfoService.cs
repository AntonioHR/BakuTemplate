using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	// [ProjectService]
	public class ProjectChaptersInfoService : BakuService
	{
		private readonly List<IChapterDefinition> _chapters;
		private readonly Dictionary<string, IChapterDefinition> _chaptersById;
		
		public IReadOnlyList<IChapterDefinition> AllChapters => _chapters;

		public ProjectChaptersInfoService(IEnumerable<IChapterDefinition> chapters)
		{
			_chapters = chapters.ToList();
			Debug.Assert(_chapters.Any());
			_chaptersById = _chapters.ToDictionary(c => c.Id);
		}

		public IChapterDefinition GetChapterById(string id)
		{
			return _chaptersById[id];
		}
		public IChapterDefinition GetNextChapter(int maxCompleted)
		{
			int next = Math.Clamp(maxCompleted + 1, 0, _chapters.Count - 1);
			return _chapters[next];
		}
	}
}