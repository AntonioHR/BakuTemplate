using System.Collections.Generic;

namespace PointNSheep.BakuEngine.BakuActions {
    public class StepBehaviourWrapperNode<T> : StepBehaviourNodeBase, IStepBehaviourPreset where T : IStepBehaviourPreset {
        public T preset; 
        public override StepBehaviourInstanceBase BuildInstance() {
            return preset.BuildInstance();
        }
    }

}
