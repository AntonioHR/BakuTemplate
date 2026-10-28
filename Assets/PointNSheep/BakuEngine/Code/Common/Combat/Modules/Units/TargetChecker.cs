using System;
using System.Linq;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Interactables;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Combat.Units {
    public class TargetChecker : ObjectCheck<Health> {
        public event Action HasTargetChanged;
        public event Action TargetChanged;
        public bool HasTarget => Target != null;
        public Health Target => targetVar.Value;
        
        private Observable<bool> hasUnitVar;
        private Observable<Health> targetVar;
        public override void OnAwake() {
            hasUnitVar = new Observable<bool>(false, OnHasUnitChanged);
            targetVar = new Observable<Health>(null, OnTargetChanged);
        }
        private void OnHasUnitChanged(bool _, bool newValue) {
            HasTargetChanged?.Invoke();
        }
        protected override void OnTriggered(Health hitter) {
            RefreshUnit();
        }
        protected override void OnExit(Health target) {
            RefreshUnit();
        }
        private void RefreshUnit() {
            targetVar.Value = InTouch.FirstOrDefault();
            hasUnitVar.Value = Target != null;
        }
        private void OnTargetChanged(Health previousvalue, Health newvalue) {
            TargetChanged?.Invoke();
        }
    }
}
