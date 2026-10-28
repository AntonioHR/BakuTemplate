using XNode;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public abstract class ConditionNodeBase : Node
    {
        [Input] public PlayerActionSetGraph.Connections.Condition parent;

        public abstract IActionCondition GenerateCondition();

        public override object GetValue(NodePort port) => null;
    }
}