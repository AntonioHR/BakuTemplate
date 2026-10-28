using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Core;

namespace PointNSheep.BakuEngine.StateStorage
{
	[SessionService]
	public class PersistentStateStorageService : PersistentBakuService<StateStorageSaveData>, IObjectStateStorage
	{
		private readonly Blackboard _blackboard = new();

		public PersistentStateStorageService(PersistentModuleParameters<StateStorageSaveData> saveParams) : base(saveParams)
		{
		}

		public override StateStorageSaveData GenerateSaveData()
		{
			return new StateStorageSaveData()
			{
				blackboard = _blackboard
			};
		}

		public T GetValueOrCreateDefault<T>(string id, T state)
		{
			return _blackboard.GetValueOrCreateDefault(id, state);
		}

		public void SetValue<T>(string id, T state)
		{
			_blackboard.SetValue(id, state);
		}
	}
}