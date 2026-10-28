using System;
using PointNSheep.BakuEngine.Combat.BulletSystem.Core;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Units {
    [RequireComponent(typeof(CombatUnit))]
    public class UnitShootCapability : MonoBehaviour, IShootDirectionSource
    {
        public TargetChecker targetChecker;
        private CombatUnit unit;
        private Health activeTarget;
        private Vector3 lastPos;
        private BulletShooter shooter;

        private void Awake() {
            unit = GetComponent<CombatUnit>();
            targetChecker.TargetChanged += OnTargetChange;
            shooter = GetComponent<BulletShooter>();
        }
        private void OnTargetChange() {
            var newTarget = targetChecker.Target;
            if (newTarget == null) {
                lastPos = activeTarget.transform.position;
            }
            activeTarget = newTarget;
        }

        private Vector2 GetDirection(Vector3 shotPos)
        {
            var targetPos = GetTargetPos();
            return (targetPos - shotPos).normalized;
        }

        public Vector2 FromPivotDirection => (GetTargetPos() - transform.position).normalized;
        public Vector2 GetDirection(BulletShooter context)
        {
            return GetDirection(context.ShotPos);
        }
        private Vector3 GetTargetPos() {
            if (activeTarget != null)
                return  activeTarget.transform.position;
            else {
                return lastPos;
            }
        }
    }
}
