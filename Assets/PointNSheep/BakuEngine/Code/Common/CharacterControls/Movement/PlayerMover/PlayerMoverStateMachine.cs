using System;
using PointNSheep.BakuEngine.StateMachines;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls {
    public class PlayerMoverStateMachine : StateMachine<PlayerMoverStateMachineContext, PlayerMoverStateMachine.State>
    {
        public override State GetDefaultState(PlayerMoverStateMachineContext context) =>
            context.Mover.FreeMoveEnabled ? new IdleFreeMoveState() : new StoppedState();


        public abstract class State : State<PlayerMoverStateMachineContext, State>
        {

            public PlayerMover Mover => Context.Mover;
            public virtual Vector2 Velocity => Mover.rb.linearVelocity;
            
            public abstract void FixedUpdate();
            public virtual void PerformLerpMovement(Vector2 dir, float? speedOverride, float distance, Action callback = null, DashStateBase.LookBehaviour lookBehaviour = DashStateBase.LookBehaviour.LookForward) {
                ExitTo(new LerpDashState(dir, speedOverride, distance, callback, lookBehaviour:lookBehaviour));
            }
            public virtual void PerformDash(Vector2 dir, float? speedOverride, float distance, Action callback = null, bool stopAtEnd = true, DashStateBase.LookBehaviour lookBehaviour = DashStateBase.LookBehaviour.LookForward) {
                ExitTo(new PhysicsDashState(dir, speedOverride, distance, callback, exitWithNoSpeed:stopAtEnd, lookBehaviour:lookBehaviour));
            }
            protected void ExitToFree() {
                if(Mover.FreeMoveEnabled)
                    ExitTo(new IdleFreeMoveState());
                else {
                    ExitTo(new IdleStoppedState());
                }
            }
            public virtual void FreeMoveEnabledChanged() {
                ExitToFree();
            }
            public virtual void CancelDash() {
            }

        }
    }

    public class PlayerMoverStateMachineContext
    {
        public readonly PlayerMover Mover;
        public Observable<bool> IsMovingByInput;

        public PlayerMoverStateMachineContext(PlayerMover mover)
        {
            Mover = mover;
        }
    }

}
