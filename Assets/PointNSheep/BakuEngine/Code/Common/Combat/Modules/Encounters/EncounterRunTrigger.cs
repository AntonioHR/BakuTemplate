using PointNSheep.BakuEngine.Combat.Encounters;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Combat {
    public class EncounterRunTrigger : BakuTriggerBase {
        public Encounter encounter;
        protected override void OnTriggered() {
            encounter.TryRun();
        }
    }
}
