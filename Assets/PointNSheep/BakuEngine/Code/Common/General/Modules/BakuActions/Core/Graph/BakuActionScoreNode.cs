using System;
using XNode;

namespace PointNSheep.BakuEngine.BakuActions {
    public abstract class BakuActionScoreNode : Node {
        [Input]
        public Link link;
        [Serializable]
        public class Link {
        }

        public abstract float Calculate(BakuActionsRunner bakuActionsRunner);
    }
}
