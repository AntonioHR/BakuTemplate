using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Combat.BulletSystem.ButtonShooter {
    public class HasAmmoConditionNode : ConditionNodeBase, IActionCondition {

        public override IActionCondition GenerateCondition() {
            return this;
        }
        public bool Check(ActionContext context) {
            ButtonShooterStatus shooterStatus = context.blackboard.GetByTypeOrComponent<ButtonShooterStatus>(context.gameObject);
            return !shooterStatus.clip.IsEmpty;
        }
        public void OnActionTriggered(ActionContext context) {
        }
    }
}
