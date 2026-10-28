using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.CharacterControls
{
	[CreateAssetMenu(menuName = "BakuEngine/CharacterControls/Installers/AimSystem")]
	public class PlayerAimSystemSceneInstaller : ScriptableObjectInstaller
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<PlayerAimCursorSystem>().AsSingle().NonLazy();
		}
	}
}