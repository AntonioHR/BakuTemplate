using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.IdTriggers;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;
using TriInspector;
using Unity.Cinemachine;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public class BulletShooter : MonoBehaviour {
        public BulletShooter parent;
        public event Action ShotComplete;
        public event Action<float> OnShotFx;
        // [Required]
        public Bullet defaultBullet;
        public BulletStats defaultBulletStats = BulletStats.Default;
        public BulletSfx defaultBulletSfx = BulletSfx.Default;
        public BulletVisuals defaultBulletVisuals = BulletVisuals.Default;
        public Hitter.Teams hittableTeams;
        [SerializeReference]
        public List<IShotModifier> defaultShotMods = new List<IShotModifier>();
        [SerializeField] private Transform shotOrigin;
        [SerializeReference]
        [SerializeField] private IBehaviour<BulletShooter>[] behaviours;
        
        public Vector3 baseScale = new Vector3(1, 1, 1);
        [Header("Fx")]
        public float fxMinIntensity = 1;
        public float fxMaxIntensity = 5;
        public Dictionary<string, object> Blackboard { get; private set; }

        public Vector3 ShotPos => shotOrigin.transform.position;
        private void Awake() {
            if (shotOrigin == null)
                shotOrigin = transform;
            Debug.Assert(shotOrigin != null);
            
            RefreshBlackboard();

            behaviours.InitBehaviours(this);
        }
        
        public void RefreshBlackboard() {
            if (parent != null)
                Blackboard = parent.Blackboard;
            else {
                var c = GetComponent<BlackboardComponent>();
                if (c != null)
                    Blackboard = c.Blackboard;
            }
        }


        public IEnumerable<Bullet> Shoot(IShot shot, Vector2 baseDirection,
            List<IBulletBehaviour> shotBehaviours = null,
            IShotModifier[] shotMods = null, BulletExtraStats? extraStats = null) {
            // Debug.Assert(Blackboard != null);
            
            Debug.Assert(gameObject!=null, gameObject);
            Debug.Assert(shotOrigin != null, gameObject);
            var basePos = shotOrigin.position;
            var context = new ShotContext()
            {
                baseDirection = baseDirection,
                basePosition = basePos,
                baseScale = baseScale,
                defaultStats = defaultBulletStats,
                defaultSfx = defaultBulletSfx,
                defaultVisuals = defaultBulletVisuals,
                bulletPrefab = defaultBullet,
                teams = hittableTeams,
                pattern = new ShotPatternEl[] { new ShotPatternEl(basePos, baseDirection, baseScale, defaultBulletStats) },
                bulletBehaviours = new List<IBulletBehaviour>((IEnumerable<IBulletBehaviour>)shotBehaviours ?? Array.Empty<IBulletBehaviour>()),
                shooter = this,
                tags =  new HashSet<string>(),
                ExtraStats = extraStats?? BulletExtraStats.Default
            };
            if (shotMods != null) {
                shotMods = shotMods as IShotModifier[] ?? shotMods.ToArray();
            } else {
                shotMods = new IShotModifier[]{ };
            }
            
            var extraShotMods = shot.GetShotMods(context);                    
            extraShotMods = extraShotMods?? Enumerable.Empty<IShotModifier>(); 
            foreach (var mod in shotMods.Concat(extraShotMods).Concat(defaultShotMods)) {
                mod.BeforePrepare(context);
            }
            shot.PrepareShot(context);
            foreach (var mod in shotMods.Concat(extraShotMods).Concat(defaultShotMods)) {
                mod.AfterPrepare(context);
            }
            var result = new List<Bullet>();
            
            foreach (var patEl in context.pattern) {
                Bullet instance = Object.Instantiate(context.bulletPrefab);
                var instanceTransform = instance.transform;
                instanceTransform.position = context.basePosition + patEl.positionOffset;
                instanceTransform.localScale = patEl.scale;
                instance.hitter.SetTeams(context.teams);
                instance.stats = patEl.stats;
                instance.sfx = context.defaultSfx;
                instance.visuals = context.defaultVisuals;
                instance.ExtraStats = context.ExtraStats;
                instance.Setup(patEl.direction, context.bulletBehaviours, context.shooter);
                result.Add(instance);
            }

            foreach (var bullet in result) {
                bullet.Shoot();
            }
            if (!shot.DisableDefaultFx)
                FireFx(shot.EffectivenessEstimateSum);
            ShotComplete?.Invoke();
            
            return result;
        }
        private void FireFx(float intensitySum) {
            
            float intensity = Mathf.InverseLerp(fxMinIntensity, fxMaxIntensity, intensitySum);
            OnShotFx?.Invoke(intensity);
        }
        public Vector3 BulletSpawnOrigin => shotOrigin.position;


        public class FireIdTrigger : IBehaviour<BulletShooter> {
            public IdTriggerContext ctxt;
            public string id = "shoot";
            public void Init(BulletShooter target) {
                target.ShotComplete += OnShoot;
            }
            private void OnShoot() {
                ctxt.FireTrigger(id);
            }
        }
        public class DoScreenShakeOnShot : IBehaviour<BulletShooter> {
            public CinemachineImpulseSource impulseSource;
            public float minImpulse = 1;
            public float maxImpulse = 3;
            public AnimationCurve intensityCurve = AnimationCurve.EaseInOut(0,0, 1, 1);
            
            public void Init(BulletShooter target) {
                target.OnShotFx += OnShoot;
            }
            private void OnShoot(float intensity) {
                float impulse = Mathf.Lerp(minImpulse, maxImpulse, intensityCurve.Evaluate(intensity));
                impulseSource.GenerateImpulse(impulse);
            }
        }
    }

    public interface IShotModifier {
        void BeforePrepare(ShotContext context);
        void AfterPrepare(ShotContext context);
    }
    public interface IShotBulletModifier {
        void OnSpawn(ShotContext context, Bullet instance);
    }
}
