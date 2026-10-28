using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    public class EncounterFinder : MonoBehaviour, ISource<Encounter> {
        private Encounter _encounterCache;

        public Encounter Encounter {
            get {
                if(_encounterCache == null)
                    _encounterCache = FindObjectsByType<Encounter>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();
                return _encounterCache;
            }
        }

        public Encounter GetTarget() {
            return Encounter;
        }
    }
}
