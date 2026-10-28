using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Core;

namespace PointNSheep.BakuEngine.Collectibles
{
	[Serializable]
	public class CollectibleSetSaveData : IModuleSaveData
	{
		public List<string> collectedItemIds = new List<string>();
	}
}