using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.ComponentToggles
{
	public sealed class BlockGate : IGateHandleTarget, IGate
	{
		private Count _localBlockCount;
		private bool? _effectiveFree;
		private int _effectiveBlockCount;
		private readonly List<BlockGate> _children = new List<BlockGate>();
		private readonly List<BlockGate> _parents = new List<BlockGate>();
		private Action<bool> _bindings;

		public bool IsGateOpen => IsFree;
		public bool IsFree => _effectiveFree ?? true;
		public int BlockCount => _effectiveBlockCount;

		public GateHandle AcquireBlock()
		{
			Block();
			return new GateHandle(this);
		}
		public void AddBinding(Action<bool> binding) => _bindings += binding;
		public void RemoveBinding(Action<bool> binding) => _bindings -= binding;
		public void AddChild(BlockGate child)
		{
			_children.Add(child);
			child._parents.Add(this);
			child.Recompute();
		}
		public void RemoveChild(BlockGate child)
		{
			_children.Remove(child);
			child._parents.Remove(this);
			child.Recompute();
		}
		
		public void LockForever()
		{
			Block();
		}

		internal void Block()
		{
			if (_localBlockCount.CountUp())
			{
				Recompute();
			}
		}

		void IGateHandleTarget.Release()
		{
			if (_localBlockCount.CountDown())
			{
				Recompute();
			}
		}
		internal void Recompute()
		{
			bool shouldBeEnabled = ParentsEnabled && !_localBlockCount.HasAny;
			if(shouldBeEnabled == _effectiveFree)
				return;
			
			_effectiveFree = shouldBeEnabled;
			_effectiveBlockCount = _localBlockCount.Value + _parents.Sum(p=>p.BlockCount);
			_bindings?.Invoke(_effectiveFree.Value);
			foreach (var child in _children)
			{
				child.Recompute();
			}
		}

		private bool ParentsEnabled => _parents.TrueForAll(p => p.IsFree);
	}
}


