using PointNSheep.BakuEngine.Combat.Encounters;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat {
    public class EncounterReward : ScriptFor<Encounter> {
        [SerializeReference]
        public ITrigger[] resultTriggers;
        protected override void OnInit() {
            Target.CombatEnded += OnEncounterCombatEnded;
        }
        private void OnEncounterCombatEnded(bool success) {
            if(success)
                foreach (var t in resultTriggers) {
                    t.Fire();
                }
        }
    }

}
