using System;
using System.Collections.Generic;
using XNode;

namespace PointNSheep.BakuEngine.BakuActions {
    public abstract class StepBehaviourNodeBase : Node, IStepBehaviourPreset {
        [Input]
        public Link link;
        [Serializable]
        public class Link {
        }

        public abstract StepBehaviourInstanceBase BuildInstance();
    }

}
