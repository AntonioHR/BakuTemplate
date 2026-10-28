using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public abstract class ConcreteActionNodeBase : PlayerActionNodeBase
    {

        [Output] public PlayerActionSetGraph.Connections.Action next;
        [Output(connectionType = ConnectionType.Override)] public PlayerActionSetGraph.Connections.Result result;
        [Output] public PlayerActionSetGraph.Connections.Cost costs;

        // [SerializeField] private ActionType actionType = ActionType.Dash;


        private IActionCost[] Costs { get; set; }

        // private HashSet<ActionType> types;

        // public override bool HasType(ActionType t, ActionContext context) => types.Contains(t);

        public override bool IsInstant(ActionContext context) => GetResult().IsInstant;

        public override bool Check(ActionContext context, bool isLink = false)
        {
            bool triggered = (isLink || Trigger.Check(context))
                         && Conditions.All(c => c.Check(context));
            
            //Costs check are only triggered if conditions are met
            if (triggered)
                return Costs.All(c => c.CanCollect(context));
            else 
                return false;
        }

        protected override void RunTriggerEffects(ActionContext context)
        {
            if (!context.fromLink)
                Trigger.OnTriggered(context);

            foreach (var cost in Costs)
            {
                cost.Collect(context);
            }
            foreach (var condition in Conditions)
            {
                condition.OnActionTriggered(context);
            }
        }

        protected override void Init()
        {
            base.Init();
            _ActiveCount = 0;
            Costs = BuildCosts().Union(BuildInnateCosts()).ToArray();
            NextOptions = BuildOptions();
        }

        public override void Run(ActionContext context)
        {
            context.actionTreeRunner.OnConcreteNodeRun(this);
        }

        public ResultNodeBase GetResult()
        {
            return this.GetOutput<ResultNodeBase>(nameof(result));
        }

        public override ConcreteActionNodeBase GetConcreteNode(ActionContext context)
        {
            return this;
        }

        private PlayerActionNodeBase[] BuildOptions()
        {
            return this.GetOutputsArray<PlayerActionNodeBase>(nameof(next));
        }
        private IEnumerable<IActionCost> BuildCosts()
        {
            return this.GetOutputsArray<CostNodeBase>(nameof(costs))
                    .Select(n => n.GenerateCost());
        }

    }
}