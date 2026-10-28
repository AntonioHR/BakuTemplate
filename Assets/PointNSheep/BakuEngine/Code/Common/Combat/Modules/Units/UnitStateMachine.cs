using System;
using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.StateMachines;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Units {
    public class UnitStateMachine : StateMachine<CombatUnit, UnitStateMachine.StateBase> {
        public class StateBase : State<CombatUnit, StateBase> {

            public virtual bool KnockbackEnabled => false;
            public virtual void Update() {
                
            }
            public virtual void OnDead() {
                ExitTo(new DyingState());
            }
            public virtual void DoKnockback(Vector2 direction, float distance, float totalStagger) {
                if(KnockbackEnabled)
                    ExitTo(new KnockbackState(direction, distance, totalStagger));
            }
            public void PerformAction(IBakuActionPreset performedAction, Action<bool> callback) {
                var state = new BakuActionState(performedAction, callback); 
                ExitTo(state);
            }
        }

        public override StateBase GetDefaultState(CombatUnit context) => Context.PreSpawned ? new FreeState() : new SpawnState();
    }


    public class FreeState : UnitStateMachine.StateBase {
        protected override void Begin() {
            Context.SetFree(true);
        }
        protected override void End() {
            Context.SetFree(false);
        }
        public override bool KnockbackEnabled => true;
    }
    
    public class KnockbackState : UnitStateMachine.StateBase {
        private readonly Vector2 direction;
        private readonly float distance;
        private readonly float totalStagger;
        private FlockingSeeker2D seeker;
        private float? duration;
        public override bool KnockbackEnabled => true;
        public KnockbackState(Vector2 direction, float distance, float totalStagger) {
            this.direction = direction;
            this.distance = distance;
            this.totalStagger = totalStagger;
        }
        protected override void Begin() {
            Context.triggerContext.FireTrigger("knockback");
            if (seeker != null) {
                seeker = Context.GetComponent<FlockingSeeker2D>();
                seeker.PerformDash(direction, distance, Context.knockbackSpeed, Finished, isBackwards: true);
            } else {
                duration = distance / Context.knockbackSpeed;
            }
        }
        public override void Update() {
            if (duration.HasValue && TimeInState > duration) {
                ExitTo(new FreeState());
            }
        }
        private void Finished() {
            ExitTo(new FreeState());
        }
        protected override void End() {
        }
    }

    public class SpawnState : UnitStateMachine.StateBase {
        protected override void Begin() {
            SetBehavioursEnabled(false);
            if (Context.spawnAction != null) {
                Context.actionRunner.Run(Context.spawnAction.preset, OnActionFinished);
            } else {
                OnActionFinished(true);
            }
        }
        private void SetBehavioursEnabled(bool b) {

            Context.hitbox.enabled = b;
            Context.Agent.enabled = b;
            if (Context.seeker != null) {
                Context.seeker.enabled = b;
            }
        }
        private void OnActionFinished(bool b) {
            SetBehavioursEnabled(true);
            ExitTo(new FreeState());
        }
    }
    
    public class DyingState : UnitStateMachine.StateBase {
        protected override void Begin() {
            Context.Agent.End();
            Context.FireDeathTriggers();
            if (Context.deathAction != null) {
                if(Context.actionRunner.HasAnAction)
                    Context.actionRunner.Cancel();
                Context.actionRunner.Run(Context.deathAction.preset, OnActionFinished);
            } else {
                OnActionFinished(true);
            }
        }
        private void OnActionFinished(bool b) {
            ExitTo(new CleanupState());
        }
    }
    
    public class BakuActionState : UnitStateMachine.StateBase {
        private readonly IBakuActionPreset performedAction;
        private readonly Action<bool> callback;
        private bool finished;
        public override bool KnockbackEnabled => true;
        public BakuActionState(IBakuActionPreset performedAction, Action<bool> callback) {
            this.performedAction = performedAction;
            this.callback = callback;
        }
        protected override void Begin() {
            Context.actionRunner.Run(performedAction, ActionFinished);
        }
        protected override void End() {
            if (finished) 
                return;
            finished = true;
            callback?.Invoke(false);
            Context.actionRunner.Cancel();
        }
        private void ActionFinished(bool successs) {
            if(finished)
                return;
            finished = true;
            callback?.Invoke(successs);
            ExitTo(new FreeState());
        }
    }
    public class CleanupState : UnitStateMachine.StateBase {
        protected override void Begin() {
            Context.Cleanup();
        }
    }
}
