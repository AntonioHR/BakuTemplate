using System;
using FMODUnity;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Audio.PriorityMusic
{
	public class SceneMusic : MonoBehaviour
	{
		public EventReference music;
		private const int Priority = 0;
		public bool stopMusicOnLeaveScene;
		private bool _initialized;
		[Inject] private MusicRequestSlot _slot;
		

		private void Start()
		{
			_initialized = true;
			_slot.Request(music, Priority);
		}

		private void OnDestroy()
		{
			if (stopMusicOnLeaveScene && _initialized)
			{
				_slot.Clear();
			}
		}
	}
}