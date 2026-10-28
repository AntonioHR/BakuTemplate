using System;
using System.Collections.Generic;
using System.Linq;
using CleverCrow.Fluid.BTs.Trees;
using PointNSheep.BakuEngine.Combat.Units;
using UnityEngine;

namespace PointNSheep.BakuEngine.Agents
{
	public class FluidBtAgent : MonoBehaviour, IAgent
	{
		[SerializeField] private BehaviorTree behaviorTree;
		private bool _started;
		private FluidBTBehaviourComponentBase[] _components;
		private List<(int prio, BehaviorTreeBuilder bt)> _addedSubtrees = new List<(int prio, BehaviorTreeBuilder bt)>();

		#region Unity Messages

		private void OnEnable()
		{
			if(_started)
				behaviorTree.Reset();
		}


		private void Start()
		{
			Init();
			_started = true;
			_components = GetComponents<FluidBTBehaviourComponentBase>();
			
			_addedSubtrees.AddRange(_components.Select(c=> (c.Priority, c.Subtree)));
			behaviorTree = BuildBt();
		}

		protected virtual void Init()
		{
		}

		private void Update()
		{
			behaviorTree?.Tick();
		}
		#endregion

			public void Reset() {
			behaviorTree.Reset();
		}
		public void AddSubtree(BehaviorTreeBuilder subtree, int priority) {
			if (_started) {
				throw new Exception("Cannot add subtrees after the agent has started");
			}
			_addedSubtrees.Add((priority, subtree));
		}
		protected BehaviorTree BuildBt() {
			var result = new BehaviorTreeBuilder(gameObject)
				.Selector("Choose Subtree");

			foreach (var component in _addedSubtrees.OrderByDescending(c=>c.prio)) {
				result = result.Splice(component.bt.Build());
			}
			
			result = result.WaitTime(.25f);
			//Close Selector
			result = result.End();
				
			return result.Build(); 
		}


		#region  IAgent Implementation
		void IAgent.End()
		{
			behaviorTree.Reset();
		}
		#endregion
	}

}