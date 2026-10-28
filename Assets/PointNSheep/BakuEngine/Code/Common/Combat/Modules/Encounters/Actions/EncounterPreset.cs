using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    [Serializable]
    public class EncounterPreset : IMultiIdSetSource, IBakuActionPreset {
        public EncounterIdsSource idsSource;
        public EncounterWavePreset[] waves;

        private void OnEnable() {
            idsSource.RefreshIds();
        }
        public string[] GetIds(string setId) {
            return idsSource.GetIds(setId);
        }
        public IBakuActionStepPreset[] GetStepOptions() {
            return new IBakuActionStepPreset[] { waves[0] };
        }
        public IBakuActionStepPreset[] GetNextOptions(IBakuActionStepPreset stepPreset) {
            int index = Array.IndexOf(waves, stepPreset) + 1;

            if (waves.Length > index)
                return new IBakuActionStepPreset[] { waves[index] };
            else {
                return null;
            }
        }

        public class Randomizer : SimpleRandomizer<EncounterPreset> {
        }
        
        public class AssetRandomizer : SimpleRandomizer<EncounterAsset>{
        }
        
        public class Selector : Selector<EncounterAsset>, ISource<EncounterPreset> {
            EncounterPreset ISource<EncounterPreset>.GetTarget() {
                return GetTarget().GetTarget();
            }
        }
        public class MultiSelector : MultiSelector<EncounterAsset>, ISource<EncounterPreset> {
            EncounterPreset ISource<EncounterPreset>.GetTarget() {
                return GetTarget().GetTarget();
            }
        }
    }

}
