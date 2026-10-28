using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine.Events;

namespace PointNSheep.BakuEngine.Combat.Encounters {
    public class EncounterTriggerProvider : ScriptFor<Encounter>,  ITriggerProvider {
        public UnityEvent _trigger;
        public enum Mode{ Start, Complete, Fail, EndAny }
        public Mode mode;
        public UnityEvent Trigger => _trigger;
        
        protected override void OnInit() {
            switch (mode) {

                case Mode.Start:
                    Target.Started += _trigger.Invoke;
                    break;
                case Mode.Complete:
                case Mode.Fail:
                case Mode.EndAny:
                    Target.CombatEnded += OnEncounterEnd;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        private void OnEncounterEnd(bool success) {
            if (EndCheck(success)) {
                _trigger.Invoke();
            }
        }
        private bool EndCheck(bool success) {
            switch (mode) {
                case Mode.Complete:
                    return success;
                case Mode.Fail:
                    return !success;
                case Mode.EndAny:
                    return true;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
