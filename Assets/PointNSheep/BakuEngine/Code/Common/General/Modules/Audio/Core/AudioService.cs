using System;
using FMOD.Studio;
using FMODUnity;
using PointNSheep.BakuEngine.Audio.PriorityMusic;
using PointNSheep.BakuEngine.Core;
using UnityEngine;
using STOP_MODE = FMOD.Studio.STOP_MODE;

namespace PointNSheep.BakuEngine.Audio.Core
{
    [ProjectService]
	public class AudioService : BakuService, IDisposable, IMusicPlayer
    {
        private EventInstance _activeMusicInstance;
        private EventReference _activeMusicReference;


        #region Music Player
        public bool IsPlaying(EventReference music)
        {
            _activeMusicInstance.getPlaybackState(out var state);
            return state == PLAYBACK_STATE.PLAYING && (_activeMusicReference.Guid == music.Guid);
        }
        public void PlayMusic(EventReference toPlay, bool ignoreIfSameMusic = true)
        {
            if(ignoreIfSameMusic && IsPlaying(toPlay))
            {
                Debug.Log($"Ignoring request to play {toPlay} because it's already playing");
                return;
            }
            Debug.Log($"Trying to play music: {toPlay}.");
            EventDescription desc = RuntimeManager.GetEventDescription(toPlay);
            if (!desc.isValid())
            {
                #if UNITY_EDITOR
                Debug.LogError($"Error with loading music. Event {toPlay.Path} is not valid");
                #endif
                return;
            }

            if (_activeMusicInstance.isValid() )
            {
                _activeMusicInstance.stop(STOP_MODE.ALLOWFADEOUT);
            }
            _activeMusicInstance = RuntimeManager.CreateInstance(toPlay);

            _activeMusicInstance.start();
            _activeMusicInstance.release(); //saves a bit of memory, FMOD will release this handle once we stop the music.
            _activeMusicReference = toPlay;
        }
        public void StopMusic()
        {
            Debug.Log("Trying to stop music.");
            _activeMusicInstance.stop(STOP_MODE.ALLOWFADEOUT);
        }
        #endregion

        #region IDisposable Implementation
        public void Dispose()
        {
            StopMusic();
            _activeMusicInstance.stop(STOP_MODE.IMMEDIATE);
            _activeMusicInstance.release();
        }
        #endregion
	}
}