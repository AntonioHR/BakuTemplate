using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots
{
	public interface ISaveSlotInfo
	{
		int Index { get; set; }
		bool IsEmptySlot { get; }
		IReadOnlyList<ISaveSlotInfoModule> InfoModules { get; }
	}
}