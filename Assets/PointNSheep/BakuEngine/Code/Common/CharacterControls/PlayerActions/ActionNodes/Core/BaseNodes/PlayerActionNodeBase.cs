using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using XNode;

namespace PointNSheep.BakuEngine.CharacterControls.Core
{
    public abstract class PlayerActionNodeBase : Node
    {

        [Input] public PlayerActionSetGraph.Connections.Action previous;
        [Output] public PlayerActionSetGraph.Connections.Property properties;
        [Output] public PlayerActionSetGraph.Connections.Condition conditions;


        protected IActionCondition[] Conditions { get; set; }

        [SerializeField] private int priority = 10;
        [SerializeField] private float comboValue = 0;


        #region Debug and Editor
        public static bool _EditorRepaint;
        private int _activeCount;

        public int _ActiveCount { get
            {
                return _activeCount;
            }
            set
            {
                _EditorRepaint = true;
                _activeCount = value;
            }
        }
        #endregion


        public IActionTrigger Trigger { get; private set; }
        public PlayerActionNodeBase[] NextOptions { get; protected set; }

        public int Priority => priority;

        public PlayerActionRootNode actionSetInfo => ((PlayerActionSetGraph)graph).info;


        protected virtual IEnumerable<IActionCondition> BuildInnateConditions()
                => Enumerable.Empty<IActionCondition>();
        protected virtual IEnumerable<IActionCost> BuildInnateCosts()
                => Enumerable.Empty<IActionCost>();



        protected abstract IActionTrigger BuildTrigger();

        protected override void Init()
        {
            _ActiveCount = 0;
            Trigger = BuildTrigger();
            NextOptions = new PlayerActionNodeBase[0];
            Conditions = BuildConditions().Union(BuildInnateConditions()).ToArray();
            Debug.Assert(Conditions != null);
        }

        protected IEnumerable<IActionCondition> BuildConditions()
        {
            return this.GetOutputsArray<ConditionNodeBase>(nameof(conditions))
                    .Select(n => n.GenerateCondition());
        }

        public T GetProperty<T>() where T : PropertyNodeBase
        {
            return this.GetOutput<T>(nameof(properties));
        }

        public abstract bool IsInstant(ActionContext context);

        // public abstract bool HasType(ActionType t, ActionContext context);

        public abstract bool Check(ActionContext context, bool isLink = false);

        public void OnTriggered(ActionContext context)
        {
            context.actionTreeRunner.ComboValue += comboValue;
            RunTriggerEffects(context);
        }

        protected abstract void RunTriggerEffects(ActionContext context);

        public abstract ConcreteActionNodeBase GetConcreteNode(ActionContext context);


        #region Boilerplate Node Stuff
        public override object GetValue(NodePort port) => null;

        public abstract void Run(ActionContext context);

        public virtual string GetPrettyName()
        {
            return $"{name}({GetType()})";
        }
        #endregion
    }
}