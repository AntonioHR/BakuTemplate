using PointNSheep.BakuEngine.CharacterControls.Core;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class IsEnabledCondition : IActionCondition
    {
        private PlayerActionNodeBase target;

        public IsEnabledCondition(PlayerActionNodeBase target)
        {
            this.target = target;
        }

        public bool Check(ActionContext context)
        {
            return context.actionTreeRunner.IsActionEnabled(target.GetConcreteNode(context));
        }

        public void OnActionTriggered(ActionContext context)
        {
        }
    }
}