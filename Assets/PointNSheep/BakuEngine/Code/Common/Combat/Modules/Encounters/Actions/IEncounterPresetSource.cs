using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    public static class EncounterPresets{

        [Serializable]
        public class Direct : ISource<EncounterPreset> {
            [InlineProperty]
            [HideLabel]
            public EncounterPreset preset;
            public EncounterPreset GetTarget() => preset;
        }
        
        [Serializable]
        public class FromAsset : ISource<EncounterPreset> {
            public EncounterAsset asset;
            public EncounterPreset GetTarget() => asset.GetTarget();
            
        }
    }
    
    
}
