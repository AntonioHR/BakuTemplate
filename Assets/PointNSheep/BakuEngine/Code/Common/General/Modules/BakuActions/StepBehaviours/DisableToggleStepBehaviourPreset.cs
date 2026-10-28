using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;
using PointNSheep.BakuEngine.MultiToggles;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    public class DisableToggleStepBehaviourPreset : IStepBehaviourPreset {
        [Range(0, 1)]
        public float t;
        public string id;
        public StepTargetLocation disablerLocation;
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        private class Instance : TimedStepBehaviourBase {
            private readonly DisableToggleStepBehaviourPreset preset;
            private MultiDisabler target;
            private bool firedDisable;
            public Instance(DisableToggleStepBehaviourPreset preset) {
                this.preset = preset;
            }
            protected override void Init() {
                target = preset.disablerLocation.Find<MultiDisabler>(this.Owner);
            }
            protected override float NormalizedFireTimeBase => preset.t;
            protected override bool ForceFire => false;
            protected override void OnFired() {
                target.AddDisable(preset.id);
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
                    target.RemoveDisable(preset.id);
                }
            }
        }
    }
}
