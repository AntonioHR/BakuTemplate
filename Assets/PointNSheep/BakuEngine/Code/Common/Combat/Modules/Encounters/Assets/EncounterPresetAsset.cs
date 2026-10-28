using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Encounters {

    [CreateAssetMenu(menuName = Paths.ScriptableObjectAny+"Combat/Encounters/Encounter Asset")]
    public class EncounterPresetAsset : EncounterAsset, IMultiIdSetSource {

        [InlineProperty]
        [HideLabel]
        public EncounterPreset encounter;
        public string[] GetIds(string setId) {
            return encounter.GetIds(setId);
        }

        public override EncounterPreset GetTarget() {
            return encounter;
        }
    }


}
