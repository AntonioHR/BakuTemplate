using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Input;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    public class BasicButtonShootActionNode : PlayerActionStateResultBase {
        [FromIdSet(ComboInputSet.ProviderId)] public string shotEndInput;
        public ButtonShootWeapon defaultWeapon;
        public override bool IsInstant => false;


        public override PlayerActionsStateMachine.StateBase GenerateState(ActionContext context) {
            return new ButtonShootingState(shotEndInput, defaultWeapon);
        }
    }

}
