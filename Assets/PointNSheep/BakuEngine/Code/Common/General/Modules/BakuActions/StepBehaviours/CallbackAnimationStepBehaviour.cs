using System;
using PointNSheep.BakuEngine.Animation;
using PointNSheep.BakuEngine.IdSets;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    [Serializable]
    public class CallbackAnimationStepBehaviour : IStepBehaviourPreset {
        
        public float startDelay = 0;
        public bool waitForAnimation = false;
        public bool loop;
        [FromIdSet]
        public string animation;
        


        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }


        public class Instance : StepBehaviourInstanceBase<CallbackAnimationStepBehaviour> {
            private float duration;
            private bool isAnimationOver;
            private bool hasAnimationStarted;
            private CallbackAnimationPlayer animationPlayer;
            public override bool RequireContinue => preset.waitForAnimation && !isAnimationOver;
            
            
    
            public Instance(CallbackAnimationStepBehaviour preset):base(preset)
            {
            }
    
            protected override void Init() {
                animationPlayer = GameObject.GetComponent<CallbackAnimationPlayer>();
                
                string animationId = preset.animation;
                if (!string.IsNullOrEmpty(animationId))
                    duration = animationPlayer.GetDuration(animationId);
            }
            public override void Begin()
            {
                if(preset.startDelay == 0)
                    PlayAnimation();
            }
            public override void Update()
            {
                if(!hasAnimationStarted && Step.ElapsedSeconds >=preset.startDelay)
                {
                    PlayAnimation();
                }
            }
    
            private void PlayAnimation()
            {
                hasAnimationStarted = true;
                if (!preset.loop)
                    animationPlayer.PlayOnce(preset.animation, OnAnimationFinished);
                else
                    animationPlayer.PlayLooped(preset.animation, OnAnimationFinished);
            }
    
            private void OnAnimationFinished()
            {
                isAnimationOver = true;
            }
    
            public override float? CalculateDuration()
            {
                return preset.waitForAnimation? (duration + preset.startDelay) : null;
            }

        }
    }
}
