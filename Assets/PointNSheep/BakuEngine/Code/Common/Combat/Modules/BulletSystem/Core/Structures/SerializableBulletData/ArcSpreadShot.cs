using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    [Serializable]
    public class ArcSpreadShot : IShot {
        public Bullet bulletOverride;
        public int shots = 3;
        public float arc = 45;
        public float angleOffset;
        public float spawnOffset;
        public float randomSpreadArc;
        public bool disableDefaultFx;
        
        [Title("Stats")]
        [HideLabel]
        [InlineProperty]
        public BulletStats stats = BulletStats.Default;
        public float baseDamage = 1;
        public Vector3 baseScale = new Vector3(1, 1, 1);
        public string spawnPointOverride;

        public bool overrideVisuals;
        
        [ShowIf(nameof(overrideVisuals))]
        public BulletVisuals visuals = BulletVisuals.Default;

        public bool overrideSfx = false;
        [ShowIf(nameof(overrideSfx))]
        [Title("Sfx")]
        [HideLabel]
        [InlineProperty]
        public BulletSfx sfx = BulletSfx.Default;

        [SerializeReference]
        public IBulletBehaviour[] extraBehaviours = Array.Empty<IBulletBehaviour>();
        [SerializeReference]
        private IShotModifier[] shotMods = Array.Empty<IShotModifier>();
        private IShot shotImplementation;


        public float EffectivenessEstimateSum => shots * stats.effectiveness;
        public float DamageEstimate => shots * baseDamage;
        public bool DisableDefaultFx => disableDefaultFx;
        public IEnumerable<IShotModifier> GetShotMods(ShotContext context) {
            return shotMods;
        }

        public void PrepareShot(ShotContext context) {
            context.bulletBehaviours.Add(new BaseDamageEffect(baseDamage));
            context.bulletBehaviours.AddRange(extraBehaviours);
            if (overrideSfx) context.defaultSfx = sfx;
            if (overrideVisuals) context.defaultVisuals = visuals;
            context.pattern = BuildPattern(context);
            if (!string.IsNullOrEmpty(spawnPointOverride))
                context.basePosition = context.shooter.Blackboard.GetPos(spawnPointOverride);
            if (bulletOverride != null)
                context.bulletPrefab = bulletOverride;
        }
        private ShotPatternEl[] BuildPattern(ShotContext context) {
            return MathExtensions.CreateSpreadPattern(context.baseDirection, arc, shots, angleOffset).Select(dir=> {
                dir = dir.WithRandomSpread(randomSpreadArc);
                return new ShotPatternEl(dir * spawnOffset, dir, baseScale, stats);
            }).ToArray();
        }
    }

}
