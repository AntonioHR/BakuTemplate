using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.Combat.Units;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    [Serializable]
    public class PerformKnockbackBehaviour : IBulletBehaviour {

        public void Register(Bullet bullet) {
            if(bullet.stats.knockbackEnabled && !bullet.stats.aoeEnabled)
                bullet.HitSomething += OnHit;
        }
        public void DeRegister(Bullet bullet) {
            if(bullet.stats.knockbackEnabled && !bullet.stats.aoeEnabled)
                bullet.HitSomething -= OnHit;
        }
        public void OnHit(Bullet bullet, Hittable hittable) {
            var direction = CalculateDirection(bullet, hittable);
            var unit = hittable.GetComponent<CombatUnit>();
            if (unit != null) {
                float defaultStagger = .25f;
                unit.DoKnockback(direction, bullet.stats.knockback, defaultStagger);
            }
        }
        private Vector2 CalculateDirection(Bullet bullet, Hittable hittable) {
            switch (bullet.stats.knockbackMode) {

                case KnockbackMode.Directional:
                    return bullet.Direction;
                case KnockbackMode.Radial:
                    return (hittable.transform.position - bullet.transform.position).normalized;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

}
