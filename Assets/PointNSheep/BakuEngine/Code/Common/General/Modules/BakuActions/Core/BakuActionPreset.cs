using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions {
    [Serializable]
    public class BakuActionPreset : IBakuActionPreset {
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
            public float minDuration = 0;
            [SerializeReference]
            public IStepBehaviourPreset[] behaviours;
            public float MinDuration => minDuration;

            public float CalculateScore(BakuActionsRunner runner) {
                return 1;
            }
            public BakuActionStepInstance BuildInstanceFor(BakuActionsRunner bakuActionsRunner) {
                return new BakuActionStepInstance(this);
            }
            public IEnumerable<StepBehaviourInstanceBase> BuildStepBehaviourInstances() {
                return behaviours.Select(s => s.BuildInstance());
            }
        }
    }
    
}
