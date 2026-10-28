using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.Hittables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    [Serializable]
    public class PerformBaseAoeBehaviour : IBulletBehaviour {

        public void Register(Bullet bullet) {
            bullet.HitSomething += OnHit;
            bullet.Killed += OnKilled;
        }
        public void DeRegister(Bullet bullet) {
            bullet.HitSomething -= OnHit;
            bullet.Killed -= OnKilled;
        }
        public void OnHit(Bullet bullet, Hittable hittable) {
            ShootAoe(bullet);
        }
        private void OnKilled(Bullet bullet) {
            if (!bullet.stats.piercing && bullet.HitCount == 0 && !bullet.WasCleared) {
                ShootAoe(bullet);
            }
        }
        private static void ShootAoe(Bullet bullet) {

            if (bullet.stats.aoeEnabled) {
                bullet.aoeShooter.hittableTeams = bullet.Origin.hittableTeams;
                bullet.aoeShooter.defaultBulletStats = bullet.stats;
                bullet.aoeShooter.defaultBulletStats.aoeEnabled = false;
                bullet.aoeShooter.defaultBulletVisuals = bullet.visuals;
                // bullet.aoeShooter.defaultBulletVisuals.hitFxEnabled = false;
                bullet.aoeShooter.baseScale = Vector3.one * bullet.stats.aoeSize;
                bullet.aoeShooter.Shoot(bullet.stats.aoeShotOverride ?? bullet.defaultAoeShot, bullet.Direction, bullet.GetAoeBehaviours(), extraStats: bullet.ExtraStats);
            }
        }
    }


}
