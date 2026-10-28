using XNode;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public abstract class PropertyNodeBase : Node
    {
        [Input] public PlayerActionSetGraph.Connections.Property parent;
    }
}