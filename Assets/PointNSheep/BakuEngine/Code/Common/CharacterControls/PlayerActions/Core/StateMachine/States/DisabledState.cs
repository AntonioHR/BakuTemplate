namespace PointNSheep.BakuEngine.CharacterControls.Core {
    public class DisabledState : PlayerActionsStateMachine.StateBase {
        public override bool IsActionAllowed(PlayerActionNodeBase action, ActionContext context) {
            return false;
        }
        public override void OnActionRequest(PlayerActionStateResultBase playerActionStateResultBase, ActionContext context) {
        }
    }
}
