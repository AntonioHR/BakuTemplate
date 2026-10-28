using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class StoppedState : PlayerMoverStateMachine.State {
        protected override void Begin() {
            Mover.rb.linearVelocity = Vector2.zero;
            
        }

        public override void FixedUpdate() {
        }
    }


}
