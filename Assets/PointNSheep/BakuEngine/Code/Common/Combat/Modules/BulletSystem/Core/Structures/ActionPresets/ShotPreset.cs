using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core.StepBehaviours;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {

    [Serializable]
    public class SimpleShotBakuActionPreset : IBakuActionPreset {
        public Step[] steps;
        
        public IBakuActionStepPreset[] GetStepOptions() {
            if (steps.Length == 0)
                return null;
            else
                return new IBakuActionStepPreset[] { steps[0] };
        }
        public IBakuActionStepPreset[] GetNextOptions(IBakuActionStepPreset stepPreset) {
            int nextIndex = Array.IndexOf(steps, stepPreset) + 1;
            if (nextIndex >= steps.Length)
                return null;
            else
                return new IBakuActionStepPreset[] { steps[nextIndex] };
        }

        [Serializable]
        public class Step : IBakuActionStepPreset {
            public float minDuration = .25f;
            public AnimationMode animationMode;
            public string animationOverride;
            [ShowInInspector]
            public string AnimationID => string.IsNullOrEmpty(animationOverride) ? DefaultAnimationID : animationOverride;
            [Title("Shot")]
            [HideLabel]
            [InlineProperty]
            [SerializeReference]
            public IShot shot;

            public enum AnimationMode {
                Animator,
                Callback
            }

            [SerializeReference]
            public IStepBehaviourPreset[] behaviours;
            private const string DefaultAnimationID = "cast";
            public float MinDuration => minDuration;

            public float CalculateScore(BakuActionsRunner runner) {
                return 1;
            }
            public BakuActionStepInstance BuildInstanceFor(BakuActionsRunner bakuActionsRunner) {
                return new BakuActionStepInstance(this);
            }
            public IEnumerable<StepBehaviourInstanceBase> BuildStepBehaviourInstances() {
                IEnumerable<StepBehaviourInstanceBase> result = behaviours.Select(s => s.BuildInstance());
                result = result.Append(GetAnimationBehaviour());
                result = result.Append(BuildAimBehaviour());
                result = result.Append(BuildShotBehaviour());
                return result ;
            }
            private StepBehaviourInstanceBase BuildAimBehaviour() {
                return new RegisterAimStepBehaviour();
            }
            private ShootStepBehaviour.Instance BuildShotBehaviour() {

                return new ShootStepBehaviour.Instance(new ShootStepBehaviour()
                {
                    fireTime = 0,
                    shotPreset = shot
                });
            }
            private StepBehaviourInstanceBase GetAnimationBehaviour() {

                switch (animationMode) {

                    case AnimationMode.Animator:
                        return new AnimatorAnimationStepBehaviour.Instance(new AnimatorAnimationStepBehaviour()
                        {
                            animation = AnimationID,
                            startDelay = 0,
                            waitForAnimation = true,
                            targetLocation =  new StepTargetLocation()
                        });
                    case AnimationMode.Callback:
                        return new CallbackAnimationStepBehaviour.Instance(new CallbackAnimationStepBehaviour()
                        {
                            animation = AnimationID,
                            startDelay = 0,
                            waitForAnimation = true
                        });
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }
    }

}
