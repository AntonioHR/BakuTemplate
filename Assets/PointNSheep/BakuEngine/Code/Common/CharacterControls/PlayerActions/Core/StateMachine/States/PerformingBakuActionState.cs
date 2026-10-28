using PointNSheep.BakuEngine.BakuActions;
using PointNSheep.BakuEngine.Wait;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls.Core {
    public class PerformingBakuActionState : PlayerActionsStateMachine.StateBase {
        private const float RecastInterval = .25f;
        private readonly IBakuActionPreset preset;
        private bool actionFinished;
        private int repeats;

        public override bool LockingState => true;

        public override bool IsActionAllowed(PlayerActionNodeBase action, ActionContext context)
        {
            return false;
        }
        public PerformingBakuActionState(IBakuActionPreset preset, int repeats) {
            this.preset = preset;
            this.repeats = repeats;
        }
        protected override void Begin()
        {
            RunAction();
        }

        private void RunAction()
        {
            //If this is not the active state, ignore
            if(this.IsActive)
                Context.BakuActionsRunner.Run(preset, OnActionFinished);
        }

        private void OnActionFinished(bool success) {
            if (success) {
                if (repeats > 0)
                {
                    repeats--;
                    CoroutineWait.ForSecondsThenDo(RecastInterval, RunAction, Context.BakuActionsRunner);
                }
                else
                {
                    actionFinished = true;
                    ExitToIdle();
                }
            }
        }
        protected override void OnEnd() {
            if (!actionFinished) {
                Context.BakuActionsRunner.Cancel();
            }
        }
    }
}
