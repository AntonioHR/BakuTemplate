using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence
{
	public interface ISaveSlotContentLoader
	{
		SaveSlotContent LoadSlotContent(int index);
	}
}