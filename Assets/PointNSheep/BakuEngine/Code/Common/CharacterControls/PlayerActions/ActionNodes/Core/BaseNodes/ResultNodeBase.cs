using XNode;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public abstract class ResultNodeBase : Node
    {
        public override object GetValue(NodePort port) => null;

        [Input] public PlayerActionSetGraph.Connections.Result result;

        public abstract bool IsInstant { get; }

        public abstract void Run(ActionContext context);
    }

    public abstract class PlayerActionStateResultBase : ResultNodeBase
    {
        public override bool IsInstant => false;
        public override void Run(ActionContext context)
        {
            context.actionStateMachine.CurrentState.OnActionRequest(this, context);
        }
        public abstract PlayerActionsStateMachine.StateBase GenerateState(ActionContext context);
    }
    public abstract class InstantActionResultNode : ResultNodeBase
    {
        public override bool IsInstant => true;
        public override void Run(ActionContext context)
        {
            RunInstantAction(context);
            context.actionTreeRunner.Reset();
        }
        protected abstract void RunInstantAction(ActionContext context);
    }
}