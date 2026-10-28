using System;
using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Inventories
{
	[Serializable]
	public class InventorySaveData
	{
		public Dictionary<string, CollectState> Items = new Dictionary<string, CollectState>();
	}
}