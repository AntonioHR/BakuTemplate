using PointNSheep.BakuEngine.Core.Preferences;

namespace PointNSheep.BakuEngine.Audio
{
	public class AudioPreferencesModule : PreferencesModule<AudioPreferences>
	{
		
	}

	public class AudioPreferences
	{
		public float musicVolume;
		public float sfxVolume;
		public float uiVolume;
	}
}