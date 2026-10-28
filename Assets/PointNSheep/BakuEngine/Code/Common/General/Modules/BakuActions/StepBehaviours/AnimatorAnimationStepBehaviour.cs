using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    [Serializable]
    public class AnimatorAnimationStepBehaviour : IStepBehaviourPreset {
        
        public float startDelay = 0;
        public bool waitForAnimation = false;
        public string animation;

        [Title("Target Location")]
        [InlineProperty]
        [HideLabel]
        public StepTargetLocation targetLocation = new StepTargetLocation();


        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        [Serializable]
        public class Parameters
        {
        }

        public class Instance : StepBehaviourInstanceBase<AnimatorAnimationStepBehaviour> {
            private bool isAnimationOver;
            private bool hasAnimationStarted;
            private Animator animationPlayer;
            private Timer playTimer;
            private float? duration;
            private FrameChecker frameChecker = new FrameChecker();
            public override bool RequireContinue => preset.waitForAnimation && !isAnimationOver;
            
            
    
            public Instance(AnimatorAnimationStepBehaviour preset):base(preset)
            {
            }
    
            protected override void Init() {
                animationPlayer = preset.targetLocation.Find<Animator>(Owner);
            }
            public override void Begin()
            {
                if (preset.startDelay == 0) {
                    PlayAnimation();
                    frameChecker.OnTriggered();
                }
            }
            public override void Update()
            {
                if (!hasAnimationStarted) {
                    
                    if(Step.ElapsedSeconds >= preset.startDelay)
                    {
                        PlayAnimation();
                    }
                    
                } else {
                    if (duration == null && !frameChecker.HasTriggeredThisFrame) {
                        duration = animationPlayer.GetCurrentAnimationLength();
                    } else if (!isAnimationOver && playTimer.ElapsedSeconds > duration) {
                        OnAnimationFinished();
                    }
                }
            }
    
            private void PlayAnimation()
            {
                hasAnimationStarted = true;
                playTimer = Timer.CreateAndStart();
                animationPlayer.Play(preset.animation, 0, 0);
            }
    
            private void OnAnimationFinished()
            {
                isAnimationOver = true;
            }
        }
    }

}
