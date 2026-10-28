using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    [Serializable]
    public class AOEShot : IShot {
        public Bullet bulletOverride;

        public float directionalOffset = 0;
        
        public Vector3 scaleMultiplier = new Vector3(1, 1, 1);

        [SerializeReference]
        public IBulletBehaviour[] extraBehaviours = Array.Empty<IBulletBehaviour>();
        public float duration = .25f;
        public float alphaMultiplier = .5f;


        public float EffectivenessEstimateSum => 0;
        public float DamageEstimate => 0;
        public bool DisableDefaultFx => true;

        public void PrepareShot(ShotContext context) {
            context.bulletBehaviours.AddRange(extraBehaviours);
            SetupVisuals(context);
            context.pattern = BuildPattern(context);
            if (bulletOverride != null) {
                context.bulletPrefab = bulletOverride;
            }
        }
        public IEnumerable<IShotModifier> GetShotMods(ShotContext context) {
            return Enumerable.Empty<IShotModifier>();
        }
        
        private void SetupVisuals(ShotContext context) {
            context.defaultVisuals.mainColor.a *= alphaMultiplier;
        }
        private ShotPatternEl[] BuildPattern(ShotContext context) {
            var stats = context.defaultStats;
            stats.piercing = true;
            stats.aoeEnabled = false;
            stats.ignoreWalls = true;
            stats.speed = 0;
            stats.range = duration;
            return new[] { new ShotPatternEl(context.baseDirection * directionalOffset, context.baseDirection, Vector3.Scale(scaleMultiplier, context.baseScale), stats) };
        }
    }
}
