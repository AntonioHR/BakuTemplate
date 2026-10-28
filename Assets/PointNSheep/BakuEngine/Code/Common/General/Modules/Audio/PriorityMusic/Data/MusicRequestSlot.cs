using System;
using FMODUnity;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Audio.PriorityMusic
{
	public class MusicRequestSlot : IDisposable
	{
		private PriorityMusicPlayer _player;
		
		private EventReference? _music;
		private RequestHandle _requestHandle;

		public MusicRequestSlot(PriorityMusicPlayer player)
		{
			_player = player;
		}
		public void Request(EventReference music, int priority)
		{
			if (_music == null || _music.Value.Guid != music.Guid)
			{
				_requestHandle?.Dispose();
				_requestHandle = null;
				_music = music;
				_requestHandle = _player.Request(music, priority);
			}
		}
		public void Dispose()
		{
			Clear();
		}
		public void Clear()
		{
			_requestHandle?.Dispose();
			_requestHandle = null;
		}
	}
}