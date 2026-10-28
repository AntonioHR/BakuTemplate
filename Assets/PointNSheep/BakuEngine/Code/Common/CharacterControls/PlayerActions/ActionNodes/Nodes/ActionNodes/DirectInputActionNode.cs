using PointNSheep.BakuEngine.CharacterControls.Core;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace PointNSheep.BakuEngine.CharacterControls
{
    public class DirectInputActionNode : ConcreteActionNodeBase
    {
        [FormerlySerializedAs("a")]
        public InputActionReference inputAction;

        protected override IActionTrigger BuildTrigger()
        {
            return new ActionTrigger(this);
        }

        private class ActionTrigger : IActionTrigger
        {
            private DirectInputActionNode node;

            public ActionTrigger(DirectInputActionNode node)
            {
                this.node = node;
            }

            public bool Check(ActionContext context)
            {
                return node.inputAction.action.WasPerformedThisFrame();
            }

            public void OnTriggered(ActionContext context)
            {
            }
        }
    }
}