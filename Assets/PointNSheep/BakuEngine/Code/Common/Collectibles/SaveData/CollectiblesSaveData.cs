using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Core;

namespace PointNSheep.BakuEngine.Collectibles
{
	[Serializable]
	public class CollectiblesSaveData : IModuleSaveData
	{
		public Dictionary<string, CollectibleSetSaveData> allSets = new Dictionary<string, CollectibleSetSaveData>();
	}
}