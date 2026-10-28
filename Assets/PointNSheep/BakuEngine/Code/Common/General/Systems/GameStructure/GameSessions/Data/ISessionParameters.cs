using System.Collections.Generic;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions.Data
{
	public interface ISessionParameters
	{
		ISaveSlotInfo SaveInfo { get; }
		List<IModuleSaveData> ModuleSaveDataList { get; }
		bool IsNewGame { get; }
	}
}