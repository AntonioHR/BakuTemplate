using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Core;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.GameStructure.Chapters.SaveData
{
	[Serializable]
	public class StoryProgress : IModuleSaveData
	{
		public int CurrentChapter;
		public Dictionary<string, ChapterSaveData> ChapterProgresses = new Dictionary<string, ChapterSaveData>();
	}
}