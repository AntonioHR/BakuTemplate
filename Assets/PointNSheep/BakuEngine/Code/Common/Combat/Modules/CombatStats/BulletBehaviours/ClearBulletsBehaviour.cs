using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours {
    [Serializable]
    public class ClearBulletsBehaviour : IBulletBehaviour {
        public const string Tag = "Clear";
        public const string WallTag = "Obstacle";
        public LayerMask layers;
        public bool wallMode = false;

        public void Register(Bullet bullet) {
            bullet.gameObject.tag = wallMode ? WallTag : Tag;
            bullet.rb.includeLayers = layers;
        }
        public void DeRegister(Bullet bullet) {
            bullet.gameObject.tag = string.Empty;
            bullet.rb.includeLayers = 0;
        }
    }
}
