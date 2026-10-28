using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class UnitActionResultNode :PlayerActionStateResultBase {
        [Output]
        public BakuActionNode.Link action;
        private BakuActionNode _actionNodeCache;
        public override bool IsInstant => false;
        protected override void Init() {
            base.Init();
            _actionNodeCache = this.GetOutput<BakuActionNode>(nameof(action));
        }


        public override PlayerActionsStateMachine.StateBase GenerateState(ActionContext context) {
            return new PerformingBakuActionState(_actionNodeCache, context.actionRepeats);
        }

    }
}
