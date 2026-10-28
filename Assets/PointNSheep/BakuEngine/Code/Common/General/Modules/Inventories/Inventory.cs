using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Inventories
{
	public class Inventory<T>
	{
		public event Action<T> ItemCollected;
		public event Action<T> ItemConsumed;
		private readonly Dictionary<T, CollectState> _states;
		

		public Inventory(Dictionary<T, CollectState> states)
		{
			_states = states;
		}

		public IEnumerable<T> UnlockedItems => _states.Where(kvp=>kvp.Value.Unlocked).Select(kvp => kvp.Key);
		public IEnumerable<T> AllItems => _states.Select(kvp => kvp.Key);
		public IEnumerable<(T asset, CollectState state)> AllEntries => _states.Select(kvp => (kvp.Key, kvp.Value));

		public int AmountHeld(T item)
		{
			return _states.TryGetValue(item, out var state) ? state.Amount : 0;
		}
		public bool IsUnlocked(T item)
		{
			if (!_states.TryGetValue(item, out var state))
				return false;
			return state.EverCollected;
		}
		public void Collect(T item)
		{
			if (!_states.TryGetValue(item, out var state))
			{
				_states[item] = CollectState.NewItemCollected();
			}
			else
			{
				state.Amount++;
				state.EverCollected = true;
			}
			ItemCollected?.Invoke(item);
		}
		public bool TryConsume(T item)
		{
			if (_states.TryGetValue(item, out var state))
			{
				Debug.Assert(state != null);
				if (state.Amount > 0)
				{
					state.Amount--;
					ItemConsumed?.Invoke(item);
					return true;
				}
			}

			return false;
		}

		public void UnlockIfMissing(T item, bool ensureHasOne = false, int amount = 1)
		{
			Debug.Assert(amount >= 0);
			if (!_states.TryGetValue(item, out var state))
			{
				_states[item] = CollectState.NewItemCollected();
			}
			else if(!state.EverCollected || ensureHasOne)
			{
				Debug.Assert(state.Amount == 0);
				state.Amount = amount;
				state.EverCollected = true;
			}
		}
		public void UnlockAll()
		{
			foreach (var (item, state) in _states)
			{
				if (!state.EverCollected)
				{
					Debug.Assert(state.Amount == 0);
					state.Amount = 1;
					state.EverCollected = true;
					ItemCollected?.Invoke(item);
				}
			}
		}
		
		public IReadOnlyDictionary<T, CollectState> States => _states;
	}
}