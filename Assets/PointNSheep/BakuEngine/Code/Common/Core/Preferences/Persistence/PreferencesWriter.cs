using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Configs;
using PointNSheep.BakuEngine.Core.Persistence.Internal;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	public class PreferencesWriter : SaveDataWriterBase<PreferencesSaveData>
	{
		private readonly PersistenceConfigs _configs;

		public PreferencesWriter(PersistenceConfigs configs, ISaveHandlesSource handlesSource,
			IEnumerable<ISaveDataBeforeWriteProcessor<PreferencesSaveData>> processors) : base(handlesSource, processors)
		{
			this._configs = configs;
		}

		protected override string BuildFileNameNoExtension()
		{
			return _configs.preferences;
		}
		public void SaveHeader(PreferencesSaveData header)
		{
			SaveData(header);
		}
	}
}