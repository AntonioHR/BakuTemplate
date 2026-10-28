using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace PointNSheep.BakuEngine.Animation
{
    [RequireComponent(typeof(Animator))]
    public class CallbackAnimationPlayer : MonoBehaviour, IAnimationClipSource
    {
        [SerializeField]
        private bool autoInit = true;
        [SerializeField]
        private AnimationSetup setup;
        [SerializeField]
        private string autoPlayLooped;


        private PlayableGraph playableGraph;


        private CallbackClipPlayable clipPlayable;
        bool hasInit = false;
        private bool paused;
        private Animator animator;

        public void Awake()
        {
            if (autoInit)
            {
                Init(setup);
                if(!string.IsNullOrEmpty(autoPlayLooped))
                {
                    PlayLooped(autoPlayLooped, null);
                }
            }

        }
        public void Init()
        {
            Init(setup);
            autoInit = false;
        }
        public void Init(AnimationSetup setup)
        {
            if(hasInit)
                Cleanup();
            playableGraph = PlayableGraph.Create($"Callback Animator - {gameObject.name}");
            playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

            var playable = ScriptPlayable<CallbackClipPlayable>.Create(playableGraph);
            clipPlayable = playable.GetBehaviour();
            clipPlayable.Initialize(setup.entries, playable, playableGraph);

            animator = GetComponent<Animator>();
            var playableOutput = AnimationPlayableOutput.Create(playableGraph, "Animation", GetComponent<Animator>());

            playableOutput.SetSourcePlayable(playable, 0);

            playableGraph.Play();
            hasInit = true;
        }
        
        public bool HasAnimation(string id)
        {
            return clipPlayable.HasAnimation(id);
        }
        public float GetDuration(string id)
        {
            return clipPlayable.GetDuration(id);
        }
        public void PlayOnce(string id, Action callback = null)
        {
            //Debug.Log($"{gameObject.name} - Play Once: {id}", gameObject);
            clipPlayable.PlayOnce(id, callback);
            Resume();
        }

        public void PlayLooped(string id, Action callback = null)
        {
            //Debug.Log($"{gameObject.name} - Play Looped: {id}", gameObject);
            clipPlayable.PlayLooped(id, callback);
            Resume();
        }

        public void Resume()
        {
            if (paused)
                playableGraph.Play();
        }

        public void Pause()
        {
            paused = true;
            playableGraph.Stop();
        }

        private void OnDestroy()
        {
            Cleanup();
        }
        private void Cleanup()
        {
            playableGraph.Stop();
            playableGraph.Destroy();
            
            hasInit = false;
        }


        void IAnimationClipSource.GetAnimationClips(List<AnimationClip> results)
        {
            if(setup == null)
            {
                return;
            }
            foreach (var e in setup.entries)
            {
                if (e.clip != null)
                    results.Add(e.clip);
            }
        }

        public void ForceEvaulate()
        {
            animator.Update(Time.deltaTime);
            playableGraph.Evaluate(Time.deltaTime);
        }
    }
}