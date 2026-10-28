using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Views
{
	public class SaveSlotDeleteRequestSignal
	{
		public ISaveSlotInfo SaveSlot { get; }

		public SaveSlotDeleteRequestSignal(ISaveSlotInfo saveSlotInfo)
		{
			this.SaveSlot = saveSlotInfo;
		}
	}
}