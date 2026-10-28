using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.GameStructure.Registries;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Installers
{
	public class RoomContextInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			Debug.Log("Installing Room Context");
			RegistratorInstaller<IRoomRuntime>.Install(Container, false);
			// RegistratorInstaller<IRoomTransitionsAnimator>.Install(Container, false);
			Container.BindInterfacesAndSelfTo<RoomFlowNotifier>().AsSingle().NonLazy();
		}
	}
}