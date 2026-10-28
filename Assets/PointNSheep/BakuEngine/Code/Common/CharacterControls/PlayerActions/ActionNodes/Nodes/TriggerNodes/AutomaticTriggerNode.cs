using PointNSheep.BakuEngine.CharacterControls.Core;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class AutomaticTriggerNode : ActionTriggerNodeBase
    {

        public override IActionTrigger BuildTrigger()
        {
            return new Trigger(this);
        }

        private class Trigger : IActionTrigger
        {
            private AutomaticTriggerNode automaticTriggerNode;

            public Trigger(AutomaticTriggerNode automaticTriggerNode)
            {
                this.automaticTriggerNode = automaticTriggerNode;
            }

            public bool Check(ActionContext context)
            {
                return context.Event is ActionFinishedEvent;
            }

            public void OnTriggered(ActionContext context)
            {

            }
        }
    }
}