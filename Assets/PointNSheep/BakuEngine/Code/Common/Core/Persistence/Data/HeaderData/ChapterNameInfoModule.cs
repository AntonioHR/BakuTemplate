using System;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence.Data.HeaderData
{
	
	[Serializable]
	public class ChapterNameInfoModule : ISaveSlotInfoModule
	{
		public string ChapterTableEntryReference;
	}
}