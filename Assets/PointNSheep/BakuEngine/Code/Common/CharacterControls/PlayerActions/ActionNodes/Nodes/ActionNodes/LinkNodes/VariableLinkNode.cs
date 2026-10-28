using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class VariableLinkNode : PlayerLinkNodeBase
    {
        public PlayerActionNodeVariable target;

        [Output] public PlayerActionSetGraph.Connections.Trigger trigger;

        public override PlayerActionNodeBase GetLinkTarget(ActionContext context)
        {
            return target.Value;
        }
        protected override IActionTrigger BuildTrigger()
        {
            return this.GetOutput<ActionTriggerNodeBase>(nameof(trigger))?.BuildTrigger();
        }
    }
    
    

}