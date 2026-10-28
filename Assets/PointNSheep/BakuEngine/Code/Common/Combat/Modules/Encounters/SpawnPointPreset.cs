using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.Combat {
    [CreateAssetMenu(menuName = Paths.ScriptableObjectAny+"Combat/Spawn Point preset" )]
    public class SpawnPointPreset : ScriptableObject {
        [FormerlySerializedAs("spawnPoints")] public string[] ids;
    }
}
