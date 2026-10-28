using PointNSheep.BakuEngine.Common.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence.Configs
{
	[CreateAssetMenu(menuName = "BakuEngine/Configs/Persistence")]
	public class PersistenceConfigs : BakuConfigs
	{
		public bool removeFileOnDeleteSlot = true;
		public int saveSlotCount = 3;
		public string savesHeader = "savesHeader";
		public string preferences = "preferences";
		public string saveSlotTemplate = "saveSlot_{0}";
	}
}