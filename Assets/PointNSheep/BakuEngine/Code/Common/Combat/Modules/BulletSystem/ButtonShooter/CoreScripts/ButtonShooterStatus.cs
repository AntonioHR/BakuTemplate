using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    public class ButtonShooterStatus : MonoBehaviour {
        public event Action WeaponChanged;
        public IntervalTimer lastShotTimer;
        [SerializeField] private ButtonShootWeapon weapon;
        [SerializeField]
        private List<BulletBehaviourAssetBase> baseShotBehaviours;
        
        public BulletClip clip;
        private BlackboardComponent blackboard;
        private List<IShotModifier> modifiers = new List<IShotModifier>();
        [SerializeReference]
        public List<IShotModifier> defaultShotModifiers;
        public string fireRateModId;
        public ClipReloader Reloader { get; private set; }
        public List<IBulletBehaviour> BaseShotBulletBehaviours { get; private set; }
        public ButtonShootWeapon Weapon {
            get => weapon;
            set {
                Debug.Assert(value != null);
                if (weapon != value) {
                    weapon = value;
                    clip = BulletClip.CreateFull(weapon.clipCapacity, weapon.reloadTime);
                    Reloader.SetToClip(clip);
                    WeaponChanged?.Invoke();
                }
            }
        }
        public StatVariable FireRateMod { get; private set; }
        public IEnumerable<IShotModifier> ShotMods => modifiers.Concat(defaultShotModifiers);

        private void Awake() {
            clip = BulletClip.CreateFull(weapon.clipCapacity, weapon.reloadTime);
            Reloader = new ClipReloader(true, clip);
            blackboard = GetComponent<BlackboardComponent>();
            BaseShotBulletBehaviours = new List<IBulletBehaviour>(baseShotBehaviours);
        }

        private void Start() {
            FireRateMod = blackboard.Get<StatVariable>(fireRateModId);
        }
        private void Update() {
            Reloader.Update();
        }


        public void AddShotMod(IShotModifier modifier) {
            modifiers.Add(modifier);
        }
        public void RemoveShotMod(IShotModifier modifier) {
            modifiers.Remove(modifier);
        }
        
        
        [Serializable]
        public class ResourceRef : IResourceRef {
            public ButtonShooterStatus shooter;
            public IResource GetResource() {
                return shooter.Reloader;
            }
        }
    }

}
