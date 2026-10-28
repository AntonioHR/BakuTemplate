using PointNSheep.BakuEngine.Audio;
using PointNSheep.BakuEngine.Core.Preferences;
using UnityEngine.UI;

namespace PointNSheep.BakuEngine.UI.DesktopUI
{
	public class AudioPreferencesUISection : PreferenceUIElement<AudioPreferencesModule, AudioPreferences>
	{
		public Slider musicVolumeSlider;
		public Slider sfxVolumeSlider;
		public Slider uiVolumeSlider;

		protected override void OnStart()
		{
			musicVolumeSlider.value = Value.musicVolume;
			musicVolumeSlider.onValueChanged.AddListener(MusicUpdated);
			sfxVolumeSlider.value = Value.sfxVolume;
			sfxVolumeSlider.onValueChanged.AddListener(SfxUpdated);
			uiVolumeSlider.value = Value.uiVolume;
			uiVolumeSlider.onValueChanged.AddListener(UIUpdated);
		}

		private void UIUpdated(float value)
		{
			Value.uiVolume = value;
			OnAnyChange();
		}

		private void SfxUpdated(float value)
		{
			Value.sfxVolume = value;
			OnAnyChange();
		}

		private void MusicUpdated(float value)
		{
			Value.musicVolume = value;
			OnAnyChange();
		}
	}
}