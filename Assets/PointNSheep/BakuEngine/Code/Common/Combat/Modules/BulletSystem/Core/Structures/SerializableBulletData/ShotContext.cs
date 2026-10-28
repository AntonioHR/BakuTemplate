using System.Collections.Generic;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.Common.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public class ShotContext {
        public BulletShooter shooter;
        public Vector3 basePosition;
        public Vector2 baseDirection;
        public BulletStats defaultStats;
        public BulletExtraStats ExtraStats;
        public BulletSfx defaultSfx;
        public Bullet bulletPrefab;
        public ShotPatternEl[] pattern;
        public Hitter.Teams teams;
        public List<IBulletBehaviour> bulletBehaviours;
        public Vector3 baseScale;
        public BulletVisuals defaultVisuals;
        public HashSet<string> tags = new HashSet<string>();
    }

    public struct ShotPatternEl {
        public Vector2 direction;
        public Vector3 positionOffset;
        public Vector3 scale;
        public BulletStats stats;
        public ShotPatternEl(Vector3 positionOffset, Vector2 direction, Vector3 scale, BulletStats stats) {
            this.positionOffset = positionOffset;
            this.direction = direction;
            this.scale = scale;
            this.stats = stats;
        }
    }
}
