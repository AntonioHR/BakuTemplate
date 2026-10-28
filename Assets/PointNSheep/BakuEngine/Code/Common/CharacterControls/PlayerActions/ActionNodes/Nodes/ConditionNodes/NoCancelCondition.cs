using System.Collections.Generic;
using PointNSheep.BakuEngine.CharacterControls.Core;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class NoCancelCondition : ConditionNodeBase, IActionCondition
    {

        public ConcreteActionNodeBase[] exceptions;
        private HashSet<ConcreteActionNodeBase> map;

        protected override void Init()
        {
            map = new HashSet<ConcreteActionNodeBase>(exceptions);
        }
        public override IActionCondition GenerateCondition()
        {
            return this;
        }

        bool IActionCondition.Check(ActionContext context)
        {
            return context.activeAction == null || map.Contains(context.activeAction as ConcreteActionNodeBase);
        }

        void IActionCondition.OnActionTriggered(ActionContext context)
        {
        }
    }
}