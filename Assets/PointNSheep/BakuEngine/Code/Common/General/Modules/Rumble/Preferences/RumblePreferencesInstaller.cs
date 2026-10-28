using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Rumble
{
	[CreateAssetMenu(menuName = "BakuEngine/Installers/Controller Rumble/Rumble Preferences")]
	public class RumblePreferencesInstaller : ScriptableObjectInstaller
	{
		public override void InstallBindings()
		{
			Container.BindInterfacesAndSelfTo<RumblePreferencesRunner>().AsSingle().NonLazy();
		}
	}
}