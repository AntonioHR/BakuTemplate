using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Configs;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public class SaveAccountHeaderWriter : SaveDataWriterBase<SaveAccountHeader>
	{
		private readonly PersistenceConfigs _configs;

		public SaveAccountHeaderWriter(PersistenceConfigs configs, ISaveHandlesSource handlesSource,
			IEnumerable<ISaveDataBeforeWriteProcessor<SaveAccountHeader>> processors) : base(handlesSource, processors)
		{
			this._configs = configs;
		}

		protected override string BuildFileNameNoExtension()
		{
			return _configs.savesHeader;
		}
		public void SaveHeader(SaveAccountHeader header)
		{
			SaveData(header);
		}
	}
}