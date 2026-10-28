using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.Hittables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    public class ParticlesOnHitBehaviour  : IBulletBehaviour {
        public bool moveToTarget = false;
        public ParticleSystem hitSystem;
        public ParticleSystem hitObstacleSystem;
        
        public void Register(Bullet bullet) {
            if(bullet.stats.aoeEnabled || !bullet.visuals.hitFxEnabled)
                return;
            if(hitObstacleSystem != null)
                bullet.Killed += OnKilled;
            bullet.HitSomething += FireRegular;
        }
        public void DeRegister(Bullet bullet) {
            if(bullet.stats.aoeEnabled || !bullet.visuals.hitFxEnabled)
                return;
            bullet.Killed -= OnKilled;
            bullet.HitSomething -= FireRegular;
        }
        private void OnKilled(Bullet bullet) {
            
            if(!Equals(bullet.KillerObstacle, null) || bullet.WasCleared)
                hitObstacleSystem.Play();
        }
        private void FireRegular(Bullet bullet, Hittable hittable) {
            if (moveToTarget) {
                hitSystem.transform.position = hittable.CenterPos;
                hitSystem.Emit(1);
            } else {
                hitSystem.Play();
            }
        }
    }
}
