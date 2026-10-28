using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Chapters.SaveData
{

	[Serializable]
	public class LinearWorldProgressSaveDataModule : ChapterSaveDataModule
	{
		public int maxVisitedRoom;
		public int maxCompletedRoom;
		public List<string> visitedDetours = new List<string>();
		public List<string> completedDetours = new List<string>();
	}
}