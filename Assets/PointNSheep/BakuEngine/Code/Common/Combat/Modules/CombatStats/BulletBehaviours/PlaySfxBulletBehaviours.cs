using System;
using FMODUnity;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.Hittables;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    public class PlayBulletSfxBulletBehaviours  : IBulletBehaviour {
        public StudioEventEmitter shootEmitter;
        public StudioEventEmitter hitEmitter;
        
        
        
        public void Register(Bullet bullet) {
            SetupEvents(bullet);
            bullet.Shot += OnShoot;
            bullet.HitSomething += OnHit;
        }
        public void DeRegister(Bullet bullet) {
            bullet.Shot -= OnShoot;
            bullet.HitSomething -= OnHit;
        }
        public void OnShoot(Bullet bullet) {
            SetupEvents(bullet);
            shootEmitter.Play();
        }
        public void OnHit(Bullet bullet, Hittable hittable) {
            hitEmitter.Play();
        }
        private void SetupEvents(Bullet bullet) {
            shootEmitter.EventReference = bullet.sfx.shootEvent;
            hitEmitter.EventReference = bullet.sfx.hitEvent;
            if (!string.IsNullOrEmpty(bullet.sfx.paramId)) {
                shootEmitter.Params = new[]
                {
                    new ParamRef()
                    {
                        Name =bullet.sfx.paramId,
                        Value = bullet.sfx.paramValue
                    }
                };
                hitEmitter.Params = new[]
                {
                    new ParamRef()
                    {
                        Name =bullet.sfx.paramId,
                        Value = bullet.sfx.paramValue
                    }
                };
            }
        }
    }


}
