using System;
using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	[Serializable]
	public class ChapterStartParams
	{
		public ChapterStartParams(IChapterDefinition chapterDefinition, RoomId? startingRoom = null, bool isReset = false)
		{
			ChapterDefinition = chapterDefinition;
			StartingRoom = startingRoom;
			IsReset =  isReset;
		}

		public bool IsReset { get; set; }

		public IChapterDefinition ChapterDefinition { get; }
		public RoomId? StartingRoom { get; }
	}
	
	
	[Serializable]
	public class ChapterExitParameters
	{
		public enum ExitMeans { Cancel, Complete, DeadEnd }

		public ChapterExitParameters(ExitMeans means)
		{
			this.Means = means;
		}

		public ExitMeans Means { get; }
	}
}