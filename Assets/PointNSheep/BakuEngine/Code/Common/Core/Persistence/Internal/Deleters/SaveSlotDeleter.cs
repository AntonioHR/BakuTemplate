using CI.QuickSave;
using CI.QuickSave.Core.Storage;
using PointNSheep.BakuEngine.Core.Persistence.Configs;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.Core.Persistence.QuickSave;
using PointNSheep.BakuEngine.Core.Persistence.Signals;
using PointNSheep.BakuEngine.Debugging;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public class SaveSlotDeleter : ISaveSlotDeleter
	{
		private readonly ISaveFileNameBuilder _nameBuilder;
		private readonly SignalBus _signalBus;
		private readonly PersistenceConfigs _configs;
		private readonly SaveSlotHeaderWriter _headerWriter;

		public SaveSlotDeleter(ISaveFileNameBuilder nameBuilder, SignalBus signalBus, PersistenceConfigs configs, SaveSlotHeaderWriter headerWriter)
		{
			_nameBuilder = nameBuilder;
			_signalBus = signalBus;
			_configs = configs;
			_headerWriter = headerWriter;
		}

		public void Delete(ISaveSlotInfo saveSlot)
		{
			if(_configs.removeFileOnDeleteSlot)
				DeleteFile(saveSlot);
			_headerWriter.Write(saveSlot.Index, new EmptySaveSlotInfo(saveSlot.Index));
			_signalBus.Fire(new SaveAccountsChangedSignal());
		}

		private void DeleteFile(ISaveSlotInfo saveSlot)
		{
			var fileName = _nameBuilder.GetFileName(saveSlot);
			var path = FileAccess.GetPathFromBase(fileName);
			PnSDebugging.Log($"Deleting save slot {saveSlot.Index}, file path: {path}");
			PnSDebugging.Assert(QuickSaveRaw.Exists(path), $"Save Slot File {path} does not exist!");
			QuickSaveExtensions.Delete(path);
		}
	}
}