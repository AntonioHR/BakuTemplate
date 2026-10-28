using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace PointNSheep.BakuEngine.Animation
{
    public class CallbackClipPlayable : PlayableBehaviour
    {
        private const int MyPlayableInputPort = 0;
        private const int MixerOutputPort = 0;

        private AnimationMixerPlayable mixer;

        private int currentIndex = -1;
        private double timeToNextClip;

        private enum Mode { Looping, Once };

        private Mode mode;

        private Action onClipOver;


        Dictionary<string, int> clipIndices = new Dictionary<string, int>();
        private float[] durations;


        #region Initialization
        public void Initialize(AnimationSetup.Entry[] entries, Playable owner, PlayableGraph graph, string defaultClip = null)
        {
            owner.SetInputCount(1);

            mixer = AnimationMixerPlayable.Create(graph, entries.Length);

            graph.Connect(mixer, MixerOutputPort, owner, MyPlayableInputPort);
            owner.SetInputWeight(MyPlayableInputPort, 1);
            durations = entries.Select(e=>e.clip.length/e.speed).ToArray();

            for (int i = 0; i < entries.Length; i++)
            {
                clipIndices.Add(entries[i].id, i);
                
                
                var clipPlayable = AnimationClipPlayable.Create(graph, entries[i].clip);
                clipPlayable.SetSpeed(entries[i].speed);
                // clipPlayable.Pause();
                graph.Connect(clipPlayable, 0, mixer, i);

                mixer.SetInputWeight(i, 1);
            }
        }

        public bool HasAnimation(string id)
        {
            return clipIndices.ContainsKey(id);
        }

        public float GetDuration(string id)
        {
            return durations[clipIndices[id]];
        }
        #endregion

        #region Playable Implementation
        public override void PrepareFrame(Playable playable, FrameData info)
        {
            if (mixer.GetInputCount() == 0)
                return;
            if (currentIndex != -1)
            {
                timeToNextClip -= info.deltaTime * info.effectiveSpeed;

                if (timeToNextClip <= 0)
                {

                    //Debug.Log(mixer.GetGraph().GetTimeUpdateMode());
                    OnClipOver();
                    return;
                }
            }

            UpdateWeights();
        }

        private void OnClipOver()
        {
            switch(mode)
            {
                case Mode.Looping:
                    onClipOver?.Invoke();
                    ChangeClipTo(currentIndex);
                    break;
                case Mode.Once:
                    var clip = GetCurrentClip();
                    clip.Pause();
                    clip.SetTime(clip.GetDuration());
                    FireAndClearCallback();
                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        private void FireAndClearCallback()
        {
            // if(onClipOver != null)
            // {
            //     Debug.Log($"Fired Callback: {onClipOver.Target.GetType().Name}.{onClipOver.Method.Name}");
            // }
            var callback = onClipOver;
            onClipOver = null;
            callback?.Invoke();
        }

        private void UpdateWeights()
        {
            for (int clipIndex = 0; clipIndex < mixer.GetInputCount(); ++clipIndex)
            {
                if (clipIndex == currentIndex)
                    mixer.SetInputWeight(clipIndex, 1.0f);
                else
                    mixer.SetInputWeight(clipIndex, 0.0f);
            }
        }
        #endregion


        public void PlayOnce(string id, Action callback)
        {
            //Debug.Log($"Requested Play Once: {id}, with callback {callback.Method.Name}");
            StopCurrent();
            mode = Mode.Once;
            Debug.AssertFormat(clipIndices.ContainsKey(id), "Key {0} not found", id);
            int indx = clipIndices[id];
            onClipOver = callback;
            ChangeClipTo(indx);
        }

        public void PlayLooped(string id, Action loopCallback)
        {
            StopCurrent();

            mode = Mode.Looping;
            Debug.AssertFormat(clipIndices.ContainsKey(id), "No Animation Clip found for Id {0}", id);
            onClipOver = loopCallback;
            ChangeClipTo(clipIndices[id]);
        }
        
        private void StopCurrent()
        {
            if (currentIndex != -1)
                GetCurrentClip().Pause();

            OnClipCancel();
        }

        private void OnClipCancel()
        {
            switch(mode)
            {
                case Mode.Looping:
                    break;
                case Mode.Once:
                    FireAndClearCallback();
                    break;
                default:
                    throw new NotImplementedException();
            }
        }

        private void ChangeClipTo(int indx)
        {
            currentIndex = indx;
            var clip = GetCurrentClip();
            timeToNextClip = clip.GetAnimationClip().length / clip.GetSpeed();
            clip.SetTime(0);
            //Setting time twice in order to stop events from firing from resetting the clip
            clip.SetTime(0);
            clip.Play();
        }

        

        private AnimationClipPlayable GetCurrentClip()
        {
            return (AnimationClipPlayable)mixer.GetInput(currentIndex);
        }

        
    }
}