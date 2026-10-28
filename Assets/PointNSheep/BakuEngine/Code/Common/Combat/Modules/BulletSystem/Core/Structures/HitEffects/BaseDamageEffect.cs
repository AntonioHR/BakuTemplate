using System.Linq;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public class BaseDamageEffect : IBulletBehaviour {
        private readonly float baseDamage;
        public BaseDamageEffect(float baseDamage) {
            this.baseDamage = baseDamage;
        }
        public void OnHit(Bullet bullet, Hittable hittable) {
            var health = hittable.GetComponent<Health>();
            if(health == null)
                return;
            
            float damage = bullet.ExtraStats.DamageModsStat.ApplyAsModifiers(baseDamage);

            if (health.IsAlive && damage > 0) {
                bool killed = health.TakeDamage(damage);

                bullet.OnDealtDamage(health, damage, killed: killed);
            }
        }
        public void Register(Bullet bullet) {
            bullet.HitSomething += OnHit;
        }
        public void DeRegister(Bullet bullet) {
            bullet.HitSomething -= OnHit;
        }
    }


}
