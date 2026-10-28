using System;
using PointNSheep.BakuEngine.Utils;
using XNode;

namespace PointNSheep.BakuEngine.BakuActions {
    [CreateNodeMenu(Paths.Actions+nameof(BakuActionNode))]
    public class BakuActionNode : Node, IBakuActionPreset {
        public string id;
        [Input]
        public Link link;
        [Output]
        public BakuActionStepNode.Link firstStep;

        private IBakuActionStepPreset[] GetNextNodes() {
            return this.GetOutputsArray<IBakuActionStepPreset>(nameof(firstStep));
        }
        

        public IBakuActionStepPreset[] GetStepOptions() {
            return GetNextNodes();
        }

        [Serializable]
        public class Link {
        }

        public IBakuActionStepPreset[] GetNextOptions(IBakuActionStepPreset stepPreset) {
            return ((BakuActionStepNode)stepPreset).GetNextStepOptions();
        }
    }
}
