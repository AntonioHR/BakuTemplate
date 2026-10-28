using System;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence.Data.HeaderData
{
	[Serializable]
	public class PlayerNameInfoModule : ISaveSlotInfoModule
	{
		public string PlayerName;
	}
}