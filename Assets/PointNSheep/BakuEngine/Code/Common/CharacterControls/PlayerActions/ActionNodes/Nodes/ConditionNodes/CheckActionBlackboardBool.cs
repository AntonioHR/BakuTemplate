using PointNSheep.BakuEngine.CharacterControls.Core;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class CheckActionBlackboardBool : ConditionNodeBase, IActionCondition
    {
        public string varId = "blocked";
        public bool invert;

        public override IActionCondition GenerateCondition()
        {
            return this;
        }

        bool IActionCondition.Check(ActionContext context)
        {
            return (((bool)context.blackboard[varId]) == true) ^ invert;
        }

        void IActionCondition.OnActionTriggered(ActionContext context)
        {
        }
    }
}