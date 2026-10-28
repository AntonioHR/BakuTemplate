using System;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    [Serializable]
    public class FireTriggersStepBehaviour  : IStepBehaviourPreset {
        [Range(0, 1)]
        public float fireTime;
        [SerializeReference]
        public ITrigger[] triggers;
        
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }
    
        public class Instance : TimedStepBehaviourBase {
            private readonly FireTriggersStepBehaviour preset;
            private IdTriggerContext ctxt;
            public Instance(FireTriggersStepBehaviour preset) {
                this.preset = preset;
            }
    
            protected override void Init() {
                ctxt = GameObject.GetComponent<IdTriggerContext>();
            }
            protected override float NormalizedFireTimeBase => preset.fireTime;
            protected override bool ForceFire => false;
            protected override void OnFired() {
                foreach (var t in preset.triggers) {
                    t.Fire();
                }
            }
        }
    }
}
