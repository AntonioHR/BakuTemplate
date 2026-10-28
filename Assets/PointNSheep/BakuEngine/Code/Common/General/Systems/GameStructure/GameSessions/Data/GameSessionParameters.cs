using System.Collections.Generic;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions.Data
{
	public class GameSessionParameters : ISessionParameters
	{
		public GameSessionParameters(ISaveSlotInfo saveInfo, List<IModuleSaveData> moduleSaveDataList, bool isNewGame)
		{
			SaveInfo = saveInfo;
			ModuleSaveDataList = moduleSaveDataList;
			IsNewGame = isNewGame;
			ModuleSaveDataList.RemoveAll(l => l == null);
		}

		public ISaveSlotInfo SaveInfo { get; }
		public List<IModuleSaveData> ModuleSaveDataList { get; }
		public bool IsNewGame { get;  }
	}
}