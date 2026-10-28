using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public class SpawnOnTargetKill : KillBehaviourBase {
        public GameObject spawn;

        protected override void OnTriggered(DamageEventParams eventParams) {
            Object.Instantiate(spawn, eventParams.target.transform.position, Quaternion.identity);
        }
    }
}
