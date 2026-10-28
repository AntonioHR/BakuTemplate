using CleverCrow.Fluid.BTs.Trees;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Agents
{
	public abstract class FluidBTBehaviourComponentBase : MonoBehaviour
	{
		private IConditionCheck _condition;
		public abstract int Priority { get; }

		private void Awake()
		{
			Init();
            
			var baseTree = GenerateSubTree();

			_condition = GetCondition();

			if (_condition != null) {
				Subtree = new BehaviorTreeBuilder(gameObject)
					.Sequence()
					.Condition($"Condition {_condition.GetType().Name}", _condition.Perform)
					.Splice(baseTree.Build())
					.End();
			} else {
				Subtree = baseTree;
			}
		}

		protected abstract IConditionCheck GetCondition();

		public BehaviorTreeBuilder Subtree { get; private set; }
		protected abstract BehaviorTreeBuilder GenerateSubTree();

		protected virtual void Init()
		{
		}
	}
}