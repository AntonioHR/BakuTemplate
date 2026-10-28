using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    public class SetupCapsuleBehaviour  : IBulletBehaviour {
        public CapsuleCollider2D col;
        public void Register(Bullet bullet) {
            var scale = bullet.transform.localScale;
            col.direction = Mathf.Abs(scale.x) > Mathf.Abs(scale.y) ? CapsuleDirection2D.Horizontal : CapsuleDirection2D.Vertical;
        }
        public void DeRegister(Bullet bullet) {
        }
    }
}
