using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.ComponentToggles
{
	public sealed class ActivationGate : IGateHandleTarget, IGate
	{
		private Count _localActivationCount;
		private bool? _effectiveFree;
		private readonly List<ActivationGate> _children = new List<ActivationGate>();
		private readonly List<ActivationGate> _parents = new List<ActivationGate>();
		private Action<bool> _bindings;

		public bool IsGateOpen => IsActive;
		public bool IsActive => _effectiveFree ?? false;

		public GateHandle AcquireActivation()
		{
			Activate();
			return new GateHandle(this);
		}
		public void AddBinding(Action<bool> binding) => _bindings += binding;
		public void RemoveBinding(Action<bool> binding) => _bindings -= binding;
		public void AddChild(ActivationGate child)
		{
			_children.Add(child);
			child._parents.Add(this);
			child.Recompute();
		}
		public void RemoveChild(ActivationGate child)
		{
			_children.Remove(child);
			child._parents.Remove(this);
			child.Recompute();
		}

		private void Activate()
		{
			if (_localActivationCount.CountUp())
			{
				Recompute();
			}
		}

		void IGateHandleTarget.Release()
		{
			if (_localActivationCount.CountDown())
			{
				Recompute();
			}
		}

		private void Recompute()
		{
			bool shouldBeEnabled = ParentsEnabled || _localActivationCount.HasAny;
			if(shouldBeEnabled == _effectiveFree)
				return;
			
			_effectiveFree = shouldBeEnabled;
			_bindings?.Invoke(_effectiveFree.Value);
			foreach (var child in _children)
			{
				child.Recompute();
			}
		}

		private bool ParentsEnabled => _parents.Any(p => p.IsActive);

	}
}