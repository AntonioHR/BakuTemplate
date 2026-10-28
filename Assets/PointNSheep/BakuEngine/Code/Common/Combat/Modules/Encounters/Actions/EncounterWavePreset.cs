using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.BakuActions;
using TriInspector;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    
    [Serializable]
    public class EncounterWavePreset : IBakuActionStepPreset {
        
        [Title("Wave")]
        public EncounterSpawn[] spawns;
        [SerializeReference]
        public IStepBehaviourPreset[] waveBehaviours;
        public float MinDuration => 0;
        public float CalculateScore(BakuActionsRunner runner) {
            return 1;
        }
        public BakuActionStepInstance BuildInstanceFor(BakuActionsRunner bakuActionsRunner) {
            return new BakuActionStepInstance(this);
        }
        public IEnumerable<StepBehaviourInstanceBase> BuildStepBehaviourInstances() {
            return waveBehaviours.Select(s => s.BuildInstance()).Append(BuildWaveStep());
        }
        private StepBehaviourInstanceBase BuildWaveStep() {
            return new EncounterWaveStepBehaviour(spawns);
        }
    }

}
