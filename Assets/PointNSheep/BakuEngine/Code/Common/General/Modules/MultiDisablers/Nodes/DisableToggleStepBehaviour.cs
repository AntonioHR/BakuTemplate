using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.CharacterControls.ActionBehaviours;
using UnityEngine;

namespace PointNSheep.BakuEngine.MultiToggles {
    public class DisableToggleStepBehaviour : StepBehaviourNodeBase {
        [Range(0, 1)]
        public float t;
        public string id;
        public StepTargetLocation disablerLocation;
        public override StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        private class Instance : TimedStepBehaviourBase {
            private readonly DisableToggleStepBehaviour node;
            private MultiDisabler target;
            private bool firedDisable;
            public Instance(DisableToggleStepBehaviour node) {
                this.node = node;
            }
            protected override void Init() {
                target = node.disablerLocation.Find<MultiDisabler>(this.Owner);
            }
            protected override float NormalizedFireTimeBase => node.t;
            protected override bool ForceFire => false;
            protected override void OnFired() {
                target.AddDisable(node.id);
            }
            public override void Complete() {
                base.Complete();
                CheckDisable();
            }
            public override void Cancel() {
                base.Cancel();
                CheckDisable();
            }
            private void CheckDisable() {
                if (Fired) {
                    Debug.Assert(!firedDisable);
                    firedDisable = true;
                    target.RemoveDisable(node.id);
                }
            }
        }
    }
}
