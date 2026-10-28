using System;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    [Serializable]
    public abstract class KillBehaviourBase : IBulletBehaviour {
        public bool firstKillOnly = true;
        public void Register(Bullet bullet) {
            bullet.DealtDamage += OnDealtDamage;
        }
        public void DeRegister(Bullet bullet) {
            bullet.DealtDamage -= OnDealtDamage;
        }
        private void OnDealtDamage(DamageEventParams eventParams) {
            if (eventParams.wasLethal) {
                if (!firstKillOnly || eventParams.killIndex == 0) {
                    OnTriggered(eventParams);
                }
            }
        }
        protected abstract void OnTriggered(DamageEventParams eventParams);
    }

}
