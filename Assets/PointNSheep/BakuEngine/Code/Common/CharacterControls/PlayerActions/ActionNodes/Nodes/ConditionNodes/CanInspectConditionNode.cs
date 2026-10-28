using PointNSheep.BakuEngine.CharacterControls.Core;
using PointNSheep.BakuEngine.ObjectInspection;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class CanInspectConditionNode : ConditionNodeBase, IActionCondition
    {
        public bool invert = false;
        public override IActionCondition GenerateCondition()
        {
            return this;
        }

        bool IActionCondition.Check(ActionContext context) {
            var inspector = context.blackboard.GetByTypeOrComponent<ObjectInspector>(context.gameObject);
            return invert ^ inspector.CanInspect;
        }

        void IActionCondition.OnActionTriggered(ActionContext context)
        {
        }
    }
}