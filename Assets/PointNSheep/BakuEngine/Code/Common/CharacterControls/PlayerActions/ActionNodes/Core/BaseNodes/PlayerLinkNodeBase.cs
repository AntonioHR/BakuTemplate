using System.Linq;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public abstract class PlayerLinkNodeBase : PlayerActionNodeBase
    {
        protected override void Init()
        {
            base.Init();
        }

        // public override bool HasType(ActionType t, ActionContext context)
        // {
        //     var target = GetLinkTarget(context);
        //
        //     return target.HasType(t, context);
        // }

        public override bool IsInstant(ActionContext context)
        {
            return true;
        }

        public abstract PlayerActionNodeBase GetLinkTarget(ActionContext context);

        public override ConcreteActionNodeBase GetConcreteNode(ActionContext context)
        {
            return GetLinkTarget(context).GetConcreteNode(context);
        }
        public override bool Check(ActionContext context, bool isLink = false)
        {
            bool triggered = isLink || Trigger.Check(context);

            if (!triggered)
                return false;
            
            var target = GetLinkTarget(context);
            if (target == null)
                return false;
            

            return target.Check(context, true) 
                             && Conditions.All(c=>c.Check(context));
        }
        protected override void RunTriggerEffects(ActionContext context)
        {
            foreach (var condition in Conditions)
            {
                condition.OnActionTriggered(context);
            }

            if (!context.fromLink)
                Trigger.OnTriggered(context);
        }

        public override void Run(ActionContext context)
        {
            context.actionTreeRunner.OnLinkNodeRun(this);
        }

    }
}