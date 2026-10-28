using PointNSheep.BakuEngine.CharacterControls.Core;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class ComboValueCheckCondition : ConditionNodeBase, IActionCondition
    {
        public float maxValue = 2;
        public override IActionCondition GenerateCondition()
        {
            return this;
        }

        bool IActionCondition.Check(ActionContext context)
        {
            return context.actionTreeRunner.ComboValue <= maxValue;
        }

        void IActionCondition.OnActionTriggered(ActionContext context)
        {
        }
    }
}