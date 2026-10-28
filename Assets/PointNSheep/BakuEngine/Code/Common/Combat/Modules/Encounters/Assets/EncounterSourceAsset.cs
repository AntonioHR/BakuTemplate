using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    [CreateAssetMenu(menuName = Paths.ScriptableObjectAny+"Combat/Encounters/Encounter Source Asset")]
    public class EncounterSourceAsset : EncounterAsset, IMultiIdSetSource {
        [SerializeReference]
        public ISource<EncounterPreset> source;
        public EncounterIdsSource idsSource;
        public string[] GetIds(string setId) {
            return idsSource.GetIds(setId);
        }

        public override EncounterPreset GetTarget() {
            return source.GetTarget();
        }
    }
}
