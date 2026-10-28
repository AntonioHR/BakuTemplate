using System;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public interface ISaveSlotInfoWriter
	{
		public void WriteInfo(ISaveSlotInfo info, int index);
	}
	
	public interface IGameSaver
	{
		event Action WillSaveGame;
		public void SaveGame();
	}
}