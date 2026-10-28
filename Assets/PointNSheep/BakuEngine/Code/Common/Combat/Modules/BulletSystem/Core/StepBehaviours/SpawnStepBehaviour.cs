using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.Core.StepBehaviours {
    [Serializable]
    public class SpawnStepBehaviour  : IStepBehaviourPreset {
        [Range(0, 1)]
        public float fireTime;
        public bool attach = false;
        public GameObject prefab;
        [SerializeReference]
        public IPositionPattern pattern;

        public string pivotOverride;
        
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        public class Instance : TimedStepBehaviourBase {
            private readonly SpawnStepBehaviour preset;
            private IShootDirectionSource _shootDirectionSource;
            private BulletShooter shooter;
            public Instance(SpawnStepBehaviour preset) {
                this.preset = preset;
            }

            protected override void Init() {
                shooter = GameObject.GetComponent<BulletShooter>();
                _shootDirectionSource = GameObject.GetComponent<IShootDirectionSource>();
            }
            protected override float NormalizedFireTimeBase => preset.fireTime;
            protected override bool ForceFire => false;
            protected override void OnFired() {
                var basePos = GetPosition();

                var positions = preset.pattern != null ? preset.pattern.GetPositions(basePos, _shootDirectionSource.GetDirection(shooter)) : new[] { (Vector2)basePos };

                foreach (var pos in positions) {
                    if(!preset.attach)
                        Object.Instantiate(preset.prefab, pos, Quaternion.identity);
                    else {
                        Object.Instantiate(preset.prefab, pos, Quaternion.identity, GetTransform());
                    }
                }
            }
            private Vector3 GetPosition() {

                if (!string.IsNullOrEmpty(preset.pivotOverride))
                    return Blackboard.GetPos(preset.pivotOverride);
                else
                    return GameObject.transform.position;
            }
            
            private Transform GetTransform() {

                if (!string.IsNullOrEmpty(preset.pivotOverride))
                    return Blackboard.Get<Transform>(preset.pivotOverride);
                else
                    return GameObject.transform;
            }
        }
    }
}
