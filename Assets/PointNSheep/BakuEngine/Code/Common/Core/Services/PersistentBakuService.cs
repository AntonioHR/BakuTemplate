using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Core.Persistence;
using Zenject;

namespace PointNSheep.BakuEngine.Core
{
	public abstract class PersistentBakuService<TSave, TConfigs> : PersistentBakuService<TSave> where TSave: IModuleSaveData, new() where TConfigs : BakuConfigs
	{
		public TConfigs Configs { get; set; }

		protected PersistentBakuService(PersistentModuleParameters<TSave> saveParams, TConfigs configs, TSave defaultSave) : base(saveParams, defaultSave)
		{
			this.Configs = configs;
		}
		protected PersistentBakuService(PersistentModuleParameters<TSave> saveParams, TConfigs configs) : base(saveParams)
		{
			this.Configs = configs;
		}

	}

	public abstract class PersistentBakuService<T> : BakuService, ISaveDataGenerator where T : IModuleSaveData, new()
	{
		protected T Save;

		protected PersistentBakuService(PersistentModuleParameters<T> saveParams, T defaultSave)
		{
			this.Save = saveParams.Save ?? defaultSave;
		}
		protected PersistentBakuService(PersistentModuleParameters<T> saveParams)
		{
			this.Save = saveParams.Save ?? new T();
		}

		public abstract T GenerateSaveData();
		
		IModuleSaveData ISaveDataGenerator.GenerateSaveData() => GenerateSaveData();
	}
}