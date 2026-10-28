using XNode;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public abstract class ActionTriggerNodeBase : Node
    {
        [Input] public PlayerActionSetGraph.Connections.Trigger trigger;
        public abstract IActionTrigger BuildTrigger();
    }
    public abstract class ActionTriggerBase<T> : IActionTrigger
        where T : ActionTriggerEvent
    {
        public bool Check(ActionContext context)
        {
            if(context.Event is T)
            {
                return Check(context, (T) context.Event);
            }
            else
            {
                return false;
            }
        }

        protected abstract bool Check(ActionContext context, T t);

        public void OnTriggered(ActionContext context)
        {
            OnTriggered(context, (T)context.Event);
        }

        protected abstract void OnTriggered(ActionContext context, T @event);
    }
}