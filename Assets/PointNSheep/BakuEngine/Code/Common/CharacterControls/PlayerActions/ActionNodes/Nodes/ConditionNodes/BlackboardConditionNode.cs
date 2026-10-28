using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.CharacterControls.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class BlackboardConditionNode : ConditionNodeBase, IActionCondition
    {
        [SerializeReference]
        public ConditionGraphAsset conditionGraph;

        public override IActionCondition GenerateCondition()
        {
            return this;
        }


        public bool Check(ActionContext context)
        {
            return conditionGraph.node.Evaluate();
        }
        public void OnActionTriggered(ActionContext context)
        {

        }
    }
}