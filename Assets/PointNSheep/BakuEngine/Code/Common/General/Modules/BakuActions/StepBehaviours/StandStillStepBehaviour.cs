using System;
using PointNSheep.BakuEngine.CharacterControls;

namespace PointNSheep.BakuEngine.BakuActions.StepBehaviours {
    [Serializable]
    public class StandStillStepBehaviour  : IStepBehaviourPreset {
        
        public StepBehaviourInstanceBase BuildInstance() {
            return new Instance(this);
        }
    
        public class Instance : StepBehaviourInstanceBase<StandStillStepBehaviour> {
            private FlockingSeeker2D target;
            public Instance(StandStillStepBehaviour preset):base(preset) {
            }
    
            protected override void Init() {
                target = GetCachedComponent<FlockingSeeker2D>();
            }
            public override void Begin() {
                if (target != null) {
                    target.AddStopRequest();   
                }
            }
            public override void Complete() {
                if (target != null)
                    target.RemoveStopRequest();
            }
            public override void Cancel() {
                if (target != null)
                    target.RemoveStopRequest();
            }
        }
    }
}
