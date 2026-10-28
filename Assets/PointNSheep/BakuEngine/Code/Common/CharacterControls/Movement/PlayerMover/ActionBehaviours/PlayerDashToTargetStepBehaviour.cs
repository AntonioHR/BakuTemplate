using System;
using PointNSheep.BakuEngine.BakuActions;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.ActionBehaviours {
    [Serializable]
    public class PlayerDashToTargetStepBehaviour : IStepBehaviourPreset {
        public PhysicsDashState.LookBehaviour lookBehaviour;
        public StepTargetLocation targetLocation;
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        public class Instance : StepBehaviourInstanceBase<PlayerDashToTargetStepBehaviour> {
            private PlayerMover mover;
            private Vector2 dir;
            private bool complete;
            private GameObject movementTarget;
            private float distance;
            public override bool RequireContinue => !complete;
            public override float? CalculateDuration() {
                return distance / mover.speed;
            }
            public Instance(PlayerDashToTargetStepBehaviour preset) : base(preset) {
            }
            protected override void Init() {
                mover = GetCachedComponent<PlayerMover>();
                movementTarget = preset.targetLocation.Find<GameObject>(Owner);
                var move = GetMoveVector();
                dir = move.normalized;
                distance = move.magnitude;
            }
            public override void Begin() {
                mover.PerformDash(dir, mover.speed, distance, callback: OnDashComplete, lookBehaviour: preset.lookBehaviour);
            }
            private void OnDashComplete() {
                complete = true;
            }
            private Vector2 GetMoveVector() {
                return (movementTarget.transform.position - mover.transform.position);
            }
            
        }
    
    }
}
