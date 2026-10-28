using PointNSheep.BakuEngine.Audio.PriorityMusic;
using PointNSheep.BakuEngine.Collectibles;
using PointNSheep.BakuEngine.Common;
using PointNSheep.BakuEngine.Core.Persistence.Installers;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Installers;
using PointNSheep.BakuEngine.GameStructure.Registries;
using PointNSheep.BakuEngine.Input;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Installers
{
	public class BakuEngineInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			SignalBusInstaller.Install(Container);
			Container.BindGroupRoots();
			Container.BindProjectServices();
			Container.BindBakuConfigs();
			Container.Install<GameStructureInstaller>();
			Container.Install<PersistenceProjectInstaller>();
			Container.Install<QuickSaveInstaller>();
			Container.Install<InputProjectInstaller>();
			Container.Install<PriorityMusicInstaller>();
			Container.Install<CollectibleSystemsInstaller>();
			Container.BindInterfacesAndSelfTo<SingleRegistry<Camera>>().AsSingle();
		}
	}
}