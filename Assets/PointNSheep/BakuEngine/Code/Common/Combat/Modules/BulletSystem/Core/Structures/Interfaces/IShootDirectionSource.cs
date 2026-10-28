using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public interface IShootDirectionSource {
        public Vector2 GetDirection(BulletShooter context);
    }

}
