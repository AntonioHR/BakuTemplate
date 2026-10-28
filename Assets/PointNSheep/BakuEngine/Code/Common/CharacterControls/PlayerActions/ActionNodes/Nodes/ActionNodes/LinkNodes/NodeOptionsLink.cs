using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class NodeOptionsLink : PlayerLinkNodeBase
    {
        [Output] public PlayerActionSetGraph.Connections.Action options;

        [Output] public PlayerActionSetGraph.Connections.Trigger trigger;

        public override PlayerActionNodeBase GetLinkTarget(ActionContext context)
        {
            var optionNodes = GetOptions().ToArray();
            var first = optionNodes.FirstOrDefault(n => PeformCheck(context, n));
            first = first?? optionNodes.First();
            
            return first;
        }

        private bool PeformCheck(ActionContext context, PlayerActionNodeBase target)
        {
            var concrete = target as ConcreteActionNodeBase;
            bool enabledCheck = !concrete || context.actionTreeRunner.IsActionEnabled(concrete);

            return enabledCheck && target.Check(context, true);
        }


        public IEnumerable<PlayerActionNodeBase> GetOptions()
        {
            return this.GetOutputsEnumerable<PlayerActionNodeBase>(nameof(options)).OrderByDescending(n => n.Priority);
        }
        protected override IActionTrigger BuildTrigger()
        {
            return this.GetOutput<ActionTriggerNodeBase>(nameof(trigger))?.BuildTrigger();
        }
    }
}