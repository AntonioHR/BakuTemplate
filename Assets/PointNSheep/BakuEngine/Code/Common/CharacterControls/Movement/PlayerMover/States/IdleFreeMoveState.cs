using PointNSheep.BakuEngine.CharacterControls.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class IdleFreeMoveState : PlayerMoverStateMachine.State {
        protected override void Begin() {
            Debug.Assert(Mover.FreeMoveEnabled);
        }

        public override void FixedUpdate()
        {
            var dir = Context.Mover.ReadMoveInput();

            Context.IsMovingByInput.SetValue(dir.sqrMagnitude > 0.01f);
            Mover.DoMovementFixedUpdate(Mover.speed, dir, Vector2.zero, out Vector2 lookDirection);
            Mover.SetLookDirection(lookDirection);
        }
        public override void FreeMoveEnabledChanged() {
            if(!Mover.FreeMoveEnabled)
                ExitTo(new IdleStoppedState());
        }
    }


}
