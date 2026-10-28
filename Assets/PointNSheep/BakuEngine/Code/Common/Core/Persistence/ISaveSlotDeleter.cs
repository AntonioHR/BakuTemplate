using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence
{
	public interface ISaveSlotDeleter
	{
		void Delete(ISaveSlotInfo saveSlot);
	}
}