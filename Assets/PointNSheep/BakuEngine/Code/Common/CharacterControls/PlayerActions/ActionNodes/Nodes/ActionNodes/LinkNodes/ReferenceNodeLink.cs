using System.Collections.Generic;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class ReferenceNodeLink : PlayerLinkNodeBase
    {
        public PlayerActionNodeBase target;

        [Output] public PlayerActionSetGraph.Connections.Trigger trigger;

        public override PlayerActionNodeBase GetLinkTarget(ActionContext context)
        {
            return target;
        }
        protected override IActionTrigger BuildTrigger()
        {
            return this.GetOutput<ActionTriggerNodeBase>(nameof(trigger))?.BuildTrigger();
        }
        protected override IEnumerable<IActionCondition> BuildInnateConditions()
        {
            return new IActionCondition[]{
                new IsEnabledCondition(target)
            };
        }
    }
}