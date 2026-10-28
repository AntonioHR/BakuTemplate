using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core.StepBehaviours {
    [Serializable]
    public class ShootStepBehaviour  : IStepBehaviourPreset {
        [Range(0, 1)]
        public float fireTime;
        [SerializeReference]
        public IShot shotPreset;
        
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        public class Instance : TimedStepBehaviourBase {
            private readonly ShootStepBehaviour node;
            private BulletShooter shooter;
            private IShootDirectionSource _shootDirectionSource;
            public Instance(ShootStepBehaviour node) {
                this.node = node;
            }

            protected override void Init() {
                shooter = GameObject.GetComponent<BulletShooter>();
                _shootDirectionSource = GameObject.GetComponent<IShootDirectionSource>();
            }
            protected override float NormalizedFireTimeBase => node.fireTime;
            protected override bool ForceFire => false;
            protected override void OnFired() {
                var dir = _shootDirectionSource.GetDirection(shooter);
                // Debug.Assert(Mathf.Approximately(dir.sqrMagnitude , 1));
                shooter.Shoot(node.shotPreset, dir);
            }
        }
    }

}
