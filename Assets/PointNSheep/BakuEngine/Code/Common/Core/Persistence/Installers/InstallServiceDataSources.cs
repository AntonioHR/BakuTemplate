using PointNSheep.BakuEngine.GameStructure.GameSessions;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.Utils;
using TypeChecker;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.Installers
{
	public static class InstallServiceDataSources
	{

		public static void BindSessionParametersAndSaveData(this DiContainer container)
		{
			container.Bind<ISessionParameters>().FromResolveGetter<ISessionLifecycleService>(s=>
			{
				Debug.Assert(s!= null);
				Debug.Log($"Resolving Session Params. Params == null? {s.CurrentSessionParameters == null}");
				return s.CurrentSessionParameters;
			});

			var allTypes = ReflectionUtils.GetConcreteSubtypesOf<IModuleSaveData>();

			foreach (var type in allTypes)
			{
				container.Bind(type).FromMethodUntyped(c => c.Container
					.Resolve<ISessionParameters>()
					.ModuleSaveDataList.Find(s => s.GetType() == type));
			}
			container.Bind<bool>().WithId("IsNewGame")
				.FromResolveGetter<ISessionParameters>(s=>
				{
					Debug.Log($"Resolving IsNewGame: params == null? {s == null}");
					return s.IsNewGame;
				}).AsSingle();
			container.Bind(typeof(PersistentModuleParameters<>)).AsTransient();

		}
	}
}