using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.StateMachines;

namespace PointNSheep.BakuEngine.CharacterControls.Core {
    public partial class PlayerActionsStateMachine : StateMachine<PlayerComboActionsController, PlayerActionsStateMachine.StateBase> {

        public abstract class StateBase : State<PlayerComboActionsController, StateBase> {

            public event Action StateEnded;
            public virtual bool LockingState => false;

            public virtual void Update() { }
            public virtual void OnActionRequest(PlayerActionStateResultBase playerActionStateResultBase, ActionContext context) {
                
                ExitTo(playerActionStateResultBase.GenerateState(context));
            }
            public virtual bool IsActionAllowed(PlayerActionNodeBase action, ActionContext context) {
                return true;
            }
            protected void ExitToIdle() {
                ExitTo(new PlayerActionsStateMachine.IdleState());
            }
            public void OnDeactivate() {
                ExitTo(new DisabledState());
            }
            protected override sealed void End() {
                StateEnded?.Invoke();
                OnEnd();
            }
            protected virtual void OnEnd() {
            }
            public void OnCancel() {
                ExitTo(new PlayerActionsStateMachine.IdleState());
            }
            public void ForcePerform(BakuActionNode action) {
                ExitTo(new PerformingBakuActionState(action, 0));
            }
        }

        public override StateBase GetDefaultState(PlayerComboActionsController context) => new PlayerActionsStateMachine.IdleState();
    }


}
