using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Audio
{
	[CreateAssetMenu(menuName = "BakuEngine/Installers/Audio/AudioPreferences")]
	public class AudioPreferencesInstaller : ScriptableObjectInstaller
	{
		public AudioPreferencesRunner.VolumeConfigs volumeConfigs;

		public override void InstallBindings()
		{
			Container.Bind<AudioPreferencesRunner>().AsSingle().WithArguments(volumeConfigs).NonLazy();
		}
	}
}