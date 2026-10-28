using System;
using FMODUnity;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    [Serializable]
    public class PlayFmodEventBehaviour  : IStepBehaviourPreset {
        [Range(0, 1)]
        public float fireTime;
        public EventReference fmodEvent;
        
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }
    
        public class Instance : TimedStepBehaviourBase {
            private readonly PlayFmodEventBehaviour preset;
            private StudioEventEmitter emitter;
            public Instance(PlayFmodEventBehaviour preset) {
                this.preset = preset;
            }
    
            protected override void Init() {
                emitter = Owner.gameObject.GetOrAddComponent<StudioEventEmitter>();
            }
            protected override float NormalizedFireTimeBase => preset.fireTime;
            protected override bool ForceFire => false;
            protected override void OnFired()
            {
                emitter.EventReference = preset.fmodEvent;
                emitter.Play();
            }
        }
    }
}
