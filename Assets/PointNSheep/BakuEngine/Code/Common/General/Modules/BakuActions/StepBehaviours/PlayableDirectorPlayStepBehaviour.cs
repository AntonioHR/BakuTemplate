using System;
using PointNSheep.BakuEngine.Animation;
using UnityEngine;
using UnityEngine.Playables;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours
{
	[Serializable]
	public class PlayableDirectorPlayStepBehaviour : IStepBehaviourPreset {
        
		public float startDelay = 0;
		public bool waitForPlayable;

		public PlayableDirector director;
		public PlayableAsset overrideAsset;

		public StepBehaviourInstanceBase BuildInstance() {
			return new Instance(this);
		}


		public class Instance : StepBehaviourInstanceBase<PlayableDirectorPlayStepBehaviour> {
			private float _duration;
			private bool _isPlayableOver;
			private bool _hasStarted;
			private PlayableDirector _playableDirector;
			private PlayableAsset _asset;
			public override bool RequireContinue => preset.waitForPlayable && !_isPlayableOver;
            
            
    
			public Instance(PlayableDirectorPlayStepBehaviour preset):base(preset)
			{
			}
    
			protected override void Init()
			{
				_playableDirector = preset.director;
				
				if(preset.overrideAsset != null)
					_playableDirector.playableAsset = preset.overrideAsset;
				_asset = _playableDirector.playableAsset;
                
				_duration = (float)_asset.duration;
			}
			public override void Begin()
			{
				if(preset.startDelay == 0)
					StartPlayback();
			}
			public override void Update()
			{
				if(!_hasStarted && Step.ElapsedSeconds >=preset.startDelay)
				{
					StartPlayback();
				}
			}
    
			private void StartPlayback()
			{
				_hasStarted = true;
				_playableDirector.Play();
				_playableDirector.stopped += OnPlayableFinished;
			}

			private void OnPlayableFinished(PlayableDirector _)
			{
				_isPlayableOver = true;
				_playableDirector.stopped -= OnPlayableFinished;
			}

			public override float? CalculateDuration()
			{
				return preset.waitForPlayable? (_duration + preset.startDelay) : null;
			}

			public override void Dispose()
			{
				_playableDirector.stopped -= OnPlayableFinished;
			}
		}
	}
}