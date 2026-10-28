using XNode;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public abstract class CostNodeBase : Node
    {
        [Input] public PlayerActionSetGraph.Connections.Cost parent;

        public abstract IActionCost GenerateCost();

        public override object GetValue(NodePort port) => null;
    }
}