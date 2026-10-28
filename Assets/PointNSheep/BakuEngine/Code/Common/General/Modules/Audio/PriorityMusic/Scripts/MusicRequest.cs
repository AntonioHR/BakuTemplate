using FMODUnity;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Audio.PriorityMusic
{
	public class MusicRequest : BakuToggleBase
	{
		public EventReference music;
		public int priority = 10;
		[Inject] private PriorityMusicPlayer _player;

		private RequestHandle _requestHandle;
		
		protected override void Refresh(bool value)
		{
			if (value)
			{
				Debug.Assert(_requestHandle == null);
				_requestHandle = _player.Request(music, priority);
			}
			else
			{
				ClearHandle();
			}
		}

		private void ClearHandle()
		{
			if (_requestHandle != null)
			{
				_requestHandle.Dispose();
				_requestHandle = null;
			}
		}

		private void OnDestroy()
		{
			ClearHandle();
		}
	}
}