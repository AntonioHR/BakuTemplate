using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter;
using PointNSheep.BakuEngine.MultiToggles;
using PointNSheep.BakuEngine.ObjectInspection;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class InspectActionResultNode :PlayerActionStateResultBase {
        public override bool IsInstant => false;


        public override PlayerActionsStateMachine.StateBase GenerateState(ActionContext context) {
            return new State();
        }

        public class State : PlayerActionsStateMachine.StateBase {
            public override bool IsActionAllowed(PlayerActionNodeBase action, ActionContext context) {
                return false;
            }
            private bool finished;
            private ObjectInspector inspector;
            private MultiDisabler toggler;

            protected override void Begin() {
                inspector = Context.blackboard.GetByTypeOrComponent<ObjectInspector>(Context.gameObject);
                inspector.Inspect(OnInspectFinished);
                
                toggler = Context.blackboard.GetByTypeOrComponent<MultiToggles.MultiDisabler>(Context.gameObject);
                toggler.AddDisable("general");
            }
            private void OnInspectFinished() {
                finished = true;
                ExitToIdle();
            }
            protected override void OnEnd() {
                toggler.RemoveDisable("general");
                Debug.Assert(finished);
            }
        }

    }
}
