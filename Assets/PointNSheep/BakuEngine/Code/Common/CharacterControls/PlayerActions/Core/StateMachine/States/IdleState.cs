namespace PointNSheep.BakuEngine.CharacterControls.Core {

    public partial class PlayerActionsStateMachine {
        public class IdleState : PlayerActionsStateMachine.StateBase {
            protected override void Begin() {
                Context.OnIdle();
            }
        }
    }
}
