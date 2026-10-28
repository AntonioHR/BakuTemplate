using System;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;
using PointNSheep.BakuEngine.IdTriggers;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    [Serializable]
    public class FireIdTriggerStepBehaviour  : IStepBehaviourPreset {
        [Range(0, 1)]
        public float fireTime;
        public string triggerId;
        
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }
    
        public class Instance : TimedStepBehaviourBase {
            private readonly FireIdTriggerStepBehaviour preset;
            private IdTriggerContext ctxt;
            public Instance(FireIdTriggerStepBehaviour preset) {
                this.preset = preset;
            }
    
            protected override void Init() {
                ctxt = GameObject.GetComponent<IdTriggerContext>();
            }
            protected override float NormalizedFireTimeBase => preset.fireTime;
            protected override bool ForceFire => false;
            protected override void OnFired() {
                ctxt.FireTrigger(preset.triggerId);
            }
        }
    }


}
