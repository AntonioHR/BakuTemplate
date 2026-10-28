using PointNSheep.BakuEngine.CharacterControls.Core;

namespace PointNSheep.BakuEngine.CharacterControls {
    public interface IStateGenerator {
        PlayerActionsStateMachine.StateBase GenerateState(ActionContext context);
    }
}
