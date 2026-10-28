using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class IdleStoppedState : StoppedState {
        protected override void Begin() {
            base.Begin();
            Debug.Assert(!Mover.FreeMoveEnabled);
        }
        public override void FreeMoveEnabledChanged() {
            ExitTo(new IdleFreeMoveState());
        }
    }
}
