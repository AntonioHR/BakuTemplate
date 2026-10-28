using FMODUnity;

namespace PointNSheep.BakuEngine.Audio.PriorityMusic
{
	public interface IMusicPlayer
	{
		bool IsPlaying(EventReference music);
		void PlayMusic(EventReference toPlay, bool ignoreIfSameMusic = true);
		void StopMusic();
	}
}