using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    [Serializable]
    public class RemoteBakuActionStep : IStepBehaviourPreset {
        [SerializeReference]
        private ISource<IBakuActionPreset> action;

        public bool waitForAction;
        public bool propagateFailure;
        public bool registerSelfInTarget;
        [ShowIf(nameof(registerSelfInTarget))]
        public string idInTarget = "action-target";
        public float startDelay;
        
        
        [Indent]
        [Title("Target Location")]
        [InlineProperty]
        [HideLabel]
        public StepTargetLocation targetLocation;


        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        [Serializable]
        public class Parameters
        {
        }

        public class Instance : StepBehaviourInstanceBase<RemoteBakuActionStep> {
            private bool finished;
            private bool hasStarted;
            private BakuActionsRunner runner;
            private FrameChecker frameChecker = new FrameChecker();
            public override bool RequireContinue => preset.waitForAction && !finished;
            
            
    
            public Instance(RemoteBakuActionStep preset):base(preset)
            {
            }
    
            protected override void Init() {
                runner = preset.targetLocation.Find<BakuActionsRunner>(Owner);
            }
            public override void Begin()
            {
                if (preset.startDelay == 0) {
                    StartAction();
                    frameChecker.OnTriggered();
                }
            }
            public override void Update()
            {
                if (!hasStarted) {
                    
                    if(Step.ElapsedSeconds >= preset.startDelay)
                    {
                        StartAction();
                    }
                    
                }
            }
    
            private void StartAction()
            {
                if (preset.registerSelfInTarget) {
                    runner.Blackboard[preset.idInTarget] = Owner.gameObject;
                }
                hasStarted = true;
                runner.Run(preset.action.GetTarget(), OnFinished);
            }
            private void OnFinished(bool success) {
                if (Owner.CurrentActionStep != Step ) {
                    return;
                }
                
                
                if (!success && preset.propagateFailure) {
                    Owner.Cancel();
                } else {
                    finished = true;
                }
            }
        }
    }


}
