using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.CameraModule
{
	public class PlayerCameraTargetsInstaller : MonoInstaller
	{
		[InlineProperty, HideLabel]
		[SerializeField] private PlayerCameraTargets targets;

		public override void InstallBindings()
		{
			Container.Bind<IPlayerCameraTargets>().To<PlayerCameraTargets>().FromInstance(targets).AsSingle();
		}
		
	}
}