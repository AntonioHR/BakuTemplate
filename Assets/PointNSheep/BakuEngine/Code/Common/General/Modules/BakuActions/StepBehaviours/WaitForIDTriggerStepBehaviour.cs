using System;
using PointNSheep.BakuEngine.IdTriggers;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    [Serializable]
    public class WaitForIDTriggerStepBehaviour : IStepBehaviourPreset {
        public string triggerId;

        public StepTargetLocation location;


        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }

        [Serializable]
        public class Parameters
        {
        }

        public class Instance : StepBehaviourInstanceBase<WaitForIDTriggerStepBehaviour> {
            private bool fired;
            private IdTriggerContext idTriggerContext;
            public override bool RequireContinue => !fired;


            public Instance(WaitForIDTriggerStepBehaviour preset):base(preset)
            {
            }
    
            protected override void Init() {
                idTriggerContext = preset.location.Find<IdTriggerContext>(Owner);
            }
            public override void Begin()
            {
                idTriggerContext.Register(preset.triggerId, OnFired);
            }
            public override void Complete() {
                idTriggerContext.Remove(preset.triggerId, OnFired);
            }
            private void OnFired() {
                fired = true;
            }
        }
    }
}
