using System;
using System.Linq;
using TriInspector;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    [Serializable]
    public class EncounterIdsSource {
        
        public SpawnSet spawnSet;
        public SpawnPointPreset spawnPointsPreset;
        private string[] _enemyIdsCache;
        private string[] _spawnPointsIdCache;

        [Button]
        public void RefreshIds() {
            
            if(spawnSet != null)
                _enemyIdsCache = spawnSet.units != null ? spawnSet.units.Keys.ToArray() : Array.Empty<string>();
            else {
                _enemyIdsCache = Array.Empty<string>();
            }
            if(spawnPointsPreset != null)
                _spawnPointsIdCache = spawnPointsPreset.ids;
            else {
                _spawnPointsIdCache = Array.Empty<string>();
            }
        }
        public string[] GetIds(string setId) {
            switch (setId) {
                case "enemy":
                    return _enemyIdsCache;
                case "spawn":
                    return _spawnPointsIdCache;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
        }
        
    }
}
