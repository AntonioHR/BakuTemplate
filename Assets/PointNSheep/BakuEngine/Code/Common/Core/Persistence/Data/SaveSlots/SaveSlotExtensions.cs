using System.Linq;

namespace PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots
{
	public static class SaveSlotExtensions
	{
		public static T GetHeaderInfoModule<T>(this ISaveSlotInfo saveSlot) where T : ISaveSlotInfoModule
		{
			if (saveSlot.InfoModules == null)
				return default;
			return saveSlot.InfoModules.OfType<T>().FirstOrDefault();
		}
	}
}