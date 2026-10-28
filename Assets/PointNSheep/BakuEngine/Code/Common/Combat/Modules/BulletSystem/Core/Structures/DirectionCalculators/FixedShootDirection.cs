using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    [Serializable]
    public class FixedShootDirection : IShootDirectionSource {
        [SerializeField] private Vector2 direction = new Vector2(1, 0);
        public Vector2 GetDirection(BulletShooter context) {
            return direction;
        }
    }
}
