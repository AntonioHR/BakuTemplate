using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Configs;
using PointNSheep.BakuEngine.Core.Persistence.Internal;

namespace PointNSheep.BakuEngine.Core.Preferences
{
	public class PreferencesReader : SaveDataReaderBase<PreferencesSaveData>
	{
		private readonly PersistenceConfigs _persistenceConfigs;
		public PreferencesReader(ISaveHandlesSource handlesSource, IEnumerable<ISaveDataAfterReadProcessor<PreferencesSaveData>> processors, PersistenceConfigs persistenceConfigs) : base(handlesSource, processors)
		{
			_persistenceConfigs = persistenceConfigs;
		}

		public PreferencesSaveData Load(bool forceReload = true) => GetData(forceReload);

		protected override string BuildFileNameNoExtension()
		{
			return _persistenceConfigs.preferences;
		}

		protected override PreferencesSaveData GetDefault()
		{
			return new PreferencesSaveData();
		}
	}
}