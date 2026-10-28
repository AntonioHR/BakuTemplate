using System;
using System.Collections.Generic;
using System.Linq;
using FMODUnity;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Combat.CombatStats.BulletBehaviours;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Localization.SmartFormat.Utilities;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core {
    public delegate void BulletDamageDelegate(DamageEventParams eventParams);

    public class DamageEventParams {
        public Bullet bullet;
        public float amount;
        public Health target;
        public bool wasLethal;
        public int killIndex;
    }
    public class Bullet : MonoBehaviour {
        #region Serialized Fields

        public Vector2 baseDirection = new Vector2(1, 0);
        [Required]
        public Rigidbody2D rb;
        [Required]
        public Hitter hitter;
        public BulletShooter aoeShooter;
        public BulletStats stats;
        public BulletExtraStats ExtraStats;
        public BulletSfx sfx;
        public BulletVisuals visuals;
        [SerializeReference]
        public IShot defaultAoeShot;

        #endregion


        [SerializeReference]
        public List<IBulletBehaviour> presetBulletBehaviours = new List<IBulletBehaviour>();
        private List<IBulletBehaviour> activeBulletBehaviours = new List<IBulletBehaviour>();
        private List<IBulletBehaviour> addedBehaviours;
        private bool killCheckEnabled;
        private Timer killTimer;
        private int killCount;
        private bool killed;
        public GameObject KillerObstacle { get; private set; }
        public GameObject ClearSource { get; private set; }
        public bool WasCleared => !object.Equals(ClearSource, null);
        public bool HitRange { get; private set; }
        public int HitCount { get; private set; }
        
        public Vector2 Direction { get; set; }
        public BulletShooter Origin { get; private set; }
        public float Duration { get; private set; }

        #region Event Functions

        private void Awake() {
            presetBulletBehaviours.RemoveAll(b => b == null);
            hitter.HitSomething += OnHit;
            hitter.BlockedByObstacle += OnBlockedByObstacle;
            hitter.Cleared += OnCleared;
            
        }
        private void Update() {
            UpdateEvent?.Invoke(this);
            if(killCheckEnabled)
                UpdateKillCheck();
        }

        #endregion

        public event Action<Bullet> UpdateEvent;
        public event Action<Bullet> Shot;
        public event Action<Bullet> Killed;
        public event Action<Bullet, Hittable> HitSomething;
        public event BulletDamageDelegate DealtDamage;
        public void Setup(Vector2 dir, List<IBulletBehaviour> behaviours, BulletShooter shooter) {
            Direction = dir;
            hitter.Direction = dir;
            hitter.enabled = true;
            Origin = shooter;
            aoeShooter.parent = Origin;
            aoeShooter.RefreshBlackboard();

            this.addedBehaviours = behaviours;
            AddBehaviours(presetBulletBehaviours);
            if (!stats.aoeEnabled) {
                AddBehaviours(behaviours);
            }
        }
        public void DisableHitter() {
            hitter.enabled = false;
        }
        private void AddBehaviours(List<IBulletBehaviour> bulletBehaviours) {
            this.activeBulletBehaviours.AddRange(bulletBehaviours);
            foreach (var behaviour in bulletBehaviours) {
                behaviour.Register(this);
            }
        }
        private void ClearAddedBehaviours() {
            foreach (var b in activeBulletBehaviours) {
                b.DeRegister(this);
            }
            activeBulletBehaviours.Clear();
        }
        private void OnHit(Hittable hittable) {
            if(!enabled)
                return;
            
            HitCount++;
            HitSomething?.Invoke(this, hittable);

            if (!stats.piercing) {
                Kill();
            }
        }
        private void OnBlockedByObstacle(GameObject obstacle) {
            KillerObstacle = obstacle;
            Kill();
        }
        private void OnCleared(GameObject obj) {
            ClearSource = obj;
            Kill();
        }

        private void Kill(bool fromKillTimer = false) {
            if(killed)
                return;
            
            if (fromKillTimer)
                HitRange = true;
            
            killed = true;
            DisableHitter();
            bool keepMoving = fromKillTimer && visuals.fadeOutMovement; 
            if(!keepMoving)
                StopMovement();
            Killed?.Invoke(this);
            BeginSelfDestruct();
        }
        public void Shoot() {
            SetupMovement();
            Shot?.Invoke(this);
        }
        private void SetupMovement() {
            rb.linearVelocity = stats.speed * Direction;
            if (!stats.disableFaceDirection)
                transform.rotation = Quaternion.AngleAxis(Direction.ToAngle() - baseDirection.ToAngle(), Vector3.forward);
            Duration = GetDuration();
            killTimer = Timer.CreateWithCountdown(Duration);
            killCheckEnabled = true;
            hitter.ignoreObstacle = stats.ignoreWalls;
        }
        private float GetDuration() {
            if(Mathf.Abs(stats.speed) > 0)
                return stats.range / stats.speed;
            else {
                return stats.range;
            }
        }
        private void UpdateKillCheck() {
            if(killTimer.CountdownOver)
                Kill(fromKillTimer:true);
        }
        private void BeginSelfDestruct() {
            Destroy(gameObject, visuals.killTime);
        }

        private void StopMovement() {
            rb.linearVelocity = Vector2.zero;
        }
        public void OnDealtDamage(Health target, float amount, bool killed) {
            var eventParams = new DamageEventParams()
            {
                bullet =  this,
                amount = amount,
                target = target,
                wasLethal = killed,
                killIndex = killCount
            };
            
            if (killed)
                killCount++;
            DealtDamage?.Invoke(eventParams);
        }
        public List<IBulletBehaviour> GetAoeBehaviours() {
            return addedBehaviours;
        }
    }

    [Serializable]
    public struct BulletStats {
        #region Serialized Fields

        public float speed;
        public float range;
        public float effectiveness;
        public bool piercing;
        public bool ignoreWalls;
        [FormerlySerializedAs("aoe")] public bool aoeEnabled;
        public float aoeSize;
        [SerializeReference]
        public IShot aoeShotOverride;
        public bool knockbackEnabled;
        [ShowIf(nameof(knockbackEnabled))]
        public float knockback;
        [ShowIf(nameof(knockbackEnabled))]
        public KnockbackMode knockbackMode;
        public bool disableFaceDirection;

        #endregion

        public static BulletStats Default=> new BulletStats()
        {
            speed =  12,
            range = 15,
            effectiveness =  1,
            piercing = false,
            aoeEnabled =  false,
            aoeSize =  1,
            knockbackEnabled = false,
            ignoreWalls =  false,
            knockback = 1
        };
    }

    public struct BulletExtraStats
    {
        public StatVariable DamageModsStat;
        
        

        public static BulletExtraStats Default=> new BulletExtraStats()
        {
            DamageModsStat =  new StatVariable(0)
        };
    }

    public enum KnockbackMode {
        Directional, Radial
    }

    [Serializable]
    public struct BulletSfx {
        #region Serialized Fields

        public EventReference shootEvent;
        public EventReference hitEvent;
        
        public string paramId;
        public int paramValue;

        #endregion

        public static BulletSfx Default => new BulletSfx()
        {

        };
    }

    [Serializable]
    public struct BulletVisuals {
        public Color mainColor;
        public Color secondaryColor;
        public int spriteShapeVariant;
        public bool hitFxEnabled;
        public BulletShapeAsset shape;
        public bool keepSpriteOnKill;
        public float killTime;
        public bool fadeOutMovement;

        public static BulletVisuals Default => new BulletVisuals()
        {
            mainColor = Color.white,
            secondaryColor = Color.red,
            hitFxEnabled =  true,
            killTime = .5f
        };
    }
}
