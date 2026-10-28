using Zenject;

namespace PointNSheep.BakuEngine.Core
{
	public class PersistentModuleParameters<T> where T: IModuleSaveData
	{
		[Inject(Id = "IsNewGame")]
		public bool IsNewGame { get; private set; }
		[InjectOptional]
		public T Save { get; private set; }
	}
}