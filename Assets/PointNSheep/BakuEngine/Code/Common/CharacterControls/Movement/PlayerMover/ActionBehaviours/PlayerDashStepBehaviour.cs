using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.ActionBehaviours {
    [Serializable]
    public class PlayerDashStepBehaviour : IStepBehaviourPreset {
        public float speed = 8;
        public float distance = 4;
        public PhysicsDashState.LookBehaviour lookBehaviour;

        public string directionOverride;
        public float Duration => Mathf.Abs(distance) / speed;
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        public class Instance : StepBehaviourInstanceBase<PlayerDashStepBehaviour> {
            private PlayerMover target;
            private Vector2 dir;
            private bool complete;
            public override bool RequireContinue => !complete;
            public Instance(PlayerDashStepBehaviour preset) : base(preset) {
            }
            protected override void Init() {
                target = GetCachedComponent<PlayerMover>();
            }
            public override void Begin() {
                dir = GetDirection();
                var finalDir = preset.distance < 0 ? -dir : dir;
                target.PerformDash(finalDir, preset.speed, Mathf.Abs(preset.distance), callback: OnDashComplete, lookBehaviour: preset.lookBehaviour);
            }
            private void OnDashComplete() {
                complete = true;
            }
            private Vector2 GetDirection() {
                if (!string.IsNullOrEmpty(preset.directionOverride)) {
                    return (Vector2)Blackboard[preset.directionOverride];
                }
                var dir = target.directionInput.action.ReadValue<Vector2>();
                if (dir.magnitude == 0)
                    dir = target.LookVector.normalized;
                return dir;
            }
        }
    }
}
    
