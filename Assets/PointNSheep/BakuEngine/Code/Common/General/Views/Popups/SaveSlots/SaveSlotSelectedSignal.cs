using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Views
{
	public class SaveSlotSelectedSignal
	{
		public ISaveSlotInfo SaveSlot { get; }

		public SaveSlotSelectedSignal(ISaveSlotInfo saveSlotInfo)
		{
			this.SaveSlot = saveSlotInfo;
		}
	}
}