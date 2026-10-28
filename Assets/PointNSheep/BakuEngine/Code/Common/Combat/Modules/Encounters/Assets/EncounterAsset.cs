using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    public abstract class EncounterAsset : ScriptableObject, ISource<EncounterPreset>
    {
        public abstract EncounterPreset GetTarget();
    }
}
