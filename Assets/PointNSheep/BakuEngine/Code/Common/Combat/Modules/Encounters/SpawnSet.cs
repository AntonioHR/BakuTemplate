using System.Linq;
using PointNSheep.BakuEngine.Combat.Units;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat {
    [CreateAssetMenu(menuName = Paths.ScriptableObjectAny+"Combat/Spawn Set" )]
    public class SpawnSet : ScriptableObject {
        public GenericDictionary<string, CombatUnit> units;
        public string[] GetIds() {
            return units.Keys.ToArray();
        }
    }

}
