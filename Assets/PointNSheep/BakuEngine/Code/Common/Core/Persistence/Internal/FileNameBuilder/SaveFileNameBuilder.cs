using PointNSheep.BakuEngine.Core.Persistence.Configs;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public class SaveFileNameBuilder : ISaveFileNameBuilder
	{
		private readonly PersistenceConfigs _configs;

		public SaveFileNameBuilder(PersistenceConfigs configs)
		{
			_configs = configs;
		}

		public string GetFileName(int slotIndex)
		{
			return string.Format(_configs.saveSlotTemplate, slotIndex);
		}

		public string GetFileName(ISaveSlotInfo slot)
		{
			return string.Format(_configs.saveSlotTemplate, slot.Index);
		}
	}
}