using System;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Combat.Hittables;

namespace PointNSheep.BakuEngine.Combat.Pickups {
    [Serializable]
    public class HealUnitOnPickup : IPickupEffect {
        public int healAmount = 5;

        public void OnPickup(Pickup me, Hittable target) {
            target.GetComponent<Health>().Heal(healAmount);
        }
    }
    
}
