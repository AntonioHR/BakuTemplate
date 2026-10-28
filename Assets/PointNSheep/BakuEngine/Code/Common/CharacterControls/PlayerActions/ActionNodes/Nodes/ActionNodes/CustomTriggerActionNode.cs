using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class CustomTriggerActionNode : ConcreteActionNodeBase
    {
        [Output] public PlayerActionSetGraph.Connections.Trigger trigger;


        protected override IActionTrigger BuildTrigger()
        {
            return this.GetOutput<ActionTriggerNodeBase>(nameof(trigger))?.BuildTrigger();
        }
    }
}