using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Configs;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public class SaveAccountHeaderReader : SaveDataReaderBase<SaveAccountHeader>, ISaveAccountHeaderProvider
	{
		private readonly PersistenceConfigs _configs;

		public SaveAccountHeaderReader(PersistenceConfigs configs, ISaveHandlesSource handlesSource,
			IEnumerable<ISaveDataAfterReadProcessor<SaveAccountHeader>> processors) : base(handlesSource, processors)
		{
			this._configs = configs;
		}

		protected override string BuildFileNameNoExtension()
		{
			return _configs.savesHeader;
		}

		protected override SaveAccountHeader GetDefault()
		{
			return new SaveAccountHeader();
		}

		public SaveAccountHeader GetSaveHeader(bool forceReload = false)
		{
			var data = GetData(forceReload:forceReload);
			return data;
		}
		
	}
}