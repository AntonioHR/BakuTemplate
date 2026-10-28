using System;
using PointNSheep.BakuEngine.BakuActions.StepBehaviours.Abstracts;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    [Serializable]
    public class ToggleObjectStepBehaviour  : IStepBehaviourPreset {
        public enum Action {
            Activate, Deactivate, Nothing
        }

        public Action startAction = Action.Activate;
        
        
        public Action endAction = Action.Deactivate;
        
        [Indent]
        [Title("Target Location")]
        [InlineProperty]
        [HideLabel]
        public StepTargetLocation targetLocation;
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }
    
        public class Instance : StepBehaviourInstanceBase<ToggleObjectStepBehaviour> {
            private GameObject target;
            public Instance(ToggleObjectStepBehaviour preset):base(preset) {
            }
    
            protected override void Init() {
                target = preset.targetLocation.Find<GameObject>(Owner);
            }
            public override void Begin() {
                FireAction(preset.startAction);
            }
            public override void Complete() {
                FireAction(preset.endAction);
            }
            public override void Cancel() {
                FireAction(preset.endAction);
            }
            private void FireAction(Action action) {
                switch (action) {

                    case Action.Activate:
                        target.gameObject.SetActive(true);
                        break;
                    case Action.Deactivate:
                        target.gameObject.SetActive(false);
                        break;
                    case Action.Nothing:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(action), action, null);
                }
            }
        }
    }
}
