using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Localization
{
	[CreateAssetMenu(menuName = "BakuEngine/Installers/Localization/Preferences")]
	public class LocalizationPreferencesInstaller : ScriptableObjectInstaller
	{
		public override void InstallBindings()
		{
			Container.Bind<LocalizationPreferencesRunner>().AsSingle().NonLazy();
		}
	}
}