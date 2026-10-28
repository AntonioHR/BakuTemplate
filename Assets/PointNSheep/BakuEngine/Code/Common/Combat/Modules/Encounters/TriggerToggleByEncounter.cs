using PointNSheep.BakuEngine.Combat.Encounters;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Combat {
    public class TriggerToggleByEncounter : ScriptFor<Encounter> {
        public bool stayOnFailed = true;
        public BakuToggleBase targetToggle;
        protected override void OnInit() {
            Target.Started += OnEncounterStart;
            Target.CombatEnded += OnEncounterCombatEnded;
            targetToggle.SetState(false);
        }
        private void OnEncounterCombatEnded(bool success) {
            if(success || !stayOnFailed)
                targetToggle.SetState(false);
        }
        private void OnEncounterStart() {
            targetToggle.SetState(true);
        }
    }

}
