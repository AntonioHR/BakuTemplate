using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.Common.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    [CreateAssetMenu(menuName = "BakuEngine/Combat/ShotEffects/Heal Resource on hit")]
    public class HealResourceOnHit  : BulletBehaviourAssetBase {
        public string resourceId;
        public string modifierId = "mana_regen_mod";
        public float baseHeal;
        public bool useEffectivenessMultiplier = true;
        public float repeatHitMultiplier = 1;
        public override void Register(Bullet bullet) {
            bullet.HitSomething += OnHit;
        }
        public override void DeRegister(Bullet bullet) {
            bullet.HitSomething -= OnHit;
        }
        public void OnHit(Bullet bullet, Hittable hittable) {
            var resource = (Stamina) bullet.Origin.Blackboard[resourceId];
            var modifier = !string.IsNullOrEmpty(modifierId)? (StatVariable)bullet.Origin.Blackboard[modifierId] : new StatVariable(0);
            float heal = modifier.ApplyAsModifiers(baseHeal);
            if (useEffectivenessMultiplier)
                heal *= bullet.stats.effectiveness;
            if (bullet.HitCount > 1)
                heal *= repeatHitMultiplier;
            resource.Recover(heal);
        }
    }

}
