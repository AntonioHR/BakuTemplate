using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;
using PointNSheep.Common.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Buffs {
    [Serializable]
    public class GrantBuffStepBehaviour  : IStepBehaviourPreset {
        [Range(0, 1)]
        public float fireTime;
        [InlineEditor]
        [SerializeReference]
        public BuffAsset buff;
        
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        public class Instance : TimedStepBehaviourBase {
            private readonly GrantBuffStepBehaviour preset;
            private BuffHolder buffsHolder;
            public Instance(GrantBuffStepBehaviour preset) {
                this.preset = preset;
            }

            protected override void Init() {
                buffsHolder = GetCachedComponent<BuffHolder>();
            }
            protected override float NormalizedFireTimeBase => preset.fireTime;
            protected override bool ForceFire => false;
            protected override void OnFired() {
                buffsHolder.AddBuff(preset.buff);
            }
        }
    }
}
