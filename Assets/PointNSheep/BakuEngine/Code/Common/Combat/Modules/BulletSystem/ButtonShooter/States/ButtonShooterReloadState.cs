// using PointNSheep.BakuEngine.Common.Actions;
// using PointNSheep.BakuEngine.Common.General.FloatingMessage;
//
// namespace PointNSheep.BakuEngine.Common.Combat.BulletSystem.ButtonShooter {
//     public class ButtonShooterReloadState : PlayerActionsStateMachine.StateBase {
//         private ButtonShooterStatus shootingStatus;
//         public override bool IsActionAllowed(PlayerActionNodeBase action, ActionContext context) {
//             return false;
//         }
//         protected override void Begin() {
//             shootingStatus = Context.GetComponent<ButtonShooterStatus>();
//             FloatingMessageManager.Instance.SpawnMessage("Reload", Context.transform);
//             
//         }
//         public override void Update() {
//             if (TimeInState > shootingStatus.Weapon.reloadTime) {
//                 base.ReturnToIdle();
//             }
//         }
//     }
// }
