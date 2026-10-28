using System;
using FMOD.Studio;
using FMODUnity;
using PointNSheep.BakuEngine.Core.Preferences;
using Zenject;

namespace PointNSheep.BakuEngine.Audio
{
	public class AudioPreferencesRunner : PreferencesRunner<AudioPreferencesModule, AudioPreferences>
	{
		private readonly VolumeConfigs _volumeConfigs;
		
		private Bus _busSfx;
		private Bus _busUI;
		private Bus _busMusic;

		public AudioPreferencesRunner(VolumeConfigs volumeConfigs)
		{
			_volumeConfigs = volumeConfigs;
		}

		#region Lifetime

		protected override void Init()
		{
			FindBuses();
		}

		protected override void Refresh(AudioPreferences value)
		{
			_busMusic.setVolume(value.musicVolume);
			_busSfx.setVolume(value.sfxVolume);
			_busUI.setVolume(value.uiVolume);
		}

		protected override AudioPreferences BuildNewData()
		{
			return new AudioPreferences()
			{
				musicVolume = 1,
				uiVolume = 1,
				sfxVolume = 1
			};
		}
		
		private void FindBuses()
		{
			_busSfx = RuntimeManager.GetBus(_volumeConfigs.busSfx);
			_busUI = RuntimeManager.GetBus(_volumeConfigs.busUI);
			_busMusic = RuntimeManager.GetBus(_volumeConfigs.busMusic);
		}
		#endregion
		
		[Serializable]
		public class VolumeConfigs
		{
			public string busUI = "bus:/Master/UI";
			public string busSfx = "bus:/Master/Sfx";
			public string busMusic = "bus:/Master/Music";
		}

	}
}