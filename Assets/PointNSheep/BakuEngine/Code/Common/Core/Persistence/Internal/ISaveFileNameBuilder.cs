using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public interface ISaveFileNameBuilder
	{
		string GetFileName(int slotIndex);
		string GetFileName(ISaveSlotInfo slot);
	}
}