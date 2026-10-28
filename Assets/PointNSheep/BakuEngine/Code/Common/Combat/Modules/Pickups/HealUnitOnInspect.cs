using System;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.ObjectInspection;

namespace PointNSheep.BakuEngine.Combat.Pickups {
    [Serializable]
    public class HealUnitOnInspect : InspectTriggerBase<Health> {
        public int healAmount = 5;
        public override void Fire(Health target) {
            target.Heal(healAmount);
        }
    }
}
