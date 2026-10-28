using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace PointNSheep.BakuEngine.UI.ItemPanel
{
	public class ItemPanel<TItem, TData> : IDisposable
		where TItem:MonoBehaviour, IPanelElement<TData>
	{
		private readonly Transform _parent;
		private readonly TItem _prefab;
		private readonly List<TItem> _items = new List<TItem>();
		private readonly IInstantiator _instantiator;
		private readonly ItemPanelSpawnBehaviour _preSpawnedChildrenBehaviour;
		private Transform[] _preSpawnedChildren;
		private readonly Action<TItem> _onSpawned;

		public IReadOnlyList<TItem> Items => _items;

		public ItemPanel(TItem prefab, Transform parent, IInstantiator instantiator = null, ItemPanelSpawnBehaviour preSpawnedChildrenBehaviour = ItemPanelSpawnBehaviour.AfterPreSpawned, Action<TItem> onSpawned = null)
		{
			_prefab = prefab;
			_parent = parent;
			_instantiator = instantiator;
			_preSpawnedChildrenBehaviour =  preSpawnedChildrenBehaviour;
			_onSpawned = onSpawned;

			if(_preSpawnedChildrenBehaviour == ItemPanelSpawnBehaviour.ClearPreSpawned)
				ClearPreSpawnedChildren();
			else
				_preSpawnedChildren = _parent.GetDirectChildren();
		}

		private void ClearPreSpawnedChildren()
		{
			foreach (Transform t in _parent.GetDirectChildren())
			{
				Object.Destroy(t.gameObject);
			}

			_preSpawnedChildren = Array.Empty<Transform>();
		}

		public void Refresh(IEnumerable<TData> data)
		{
			int i = 0;
			bool amountChanged = false;
			foreach (var d in data)
			{
				if (_items.Count == i)
				{
					amountChanged = true;
					SpawnNewItem(d);
				}
				else
				{
					_items[i].Refresh(d);
				}

				i++;
			}
			while (_items.Count > i)
			{
				amountChanged = true;
				DestroyAndRemoveItem(i);
			}

			if (amountChanged && _preSpawnedChildrenBehaviour == ItemPanelSpawnBehaviour.BeforePreSpawned)
			{
				foreach (Transform t in _preSpawnedChildren)
				{
					t.SetAsLastSibling();
				}
			}
		}
		public void Dispose()
		{
			foreach (var item in _items)
			{
				Object.Destroy(item.gameObject);
			}
		}
		private void SpawnNewItem(TData data)
		{
			var instance = 
					_instantiator?.InstantiatePrefabForComponent<TItem>(_prefab, _parent)
					?? Object.Instantiate(_prefab, _parent);
			_items.Add(instance);
			instance.OnSpawned();
			if(_onSpawned != null)
				_onSpawned(instance);
			instance.Refresh(data);
		}
		private void DestroyAndRemoveItem(int i)
		{
			Object.Destroy(_items[i].gameObject);
			_items.RemoveAt(i);
		}

	}

	public enum ItemPanelSpawnBehaviour { BeforePreSpawned, AfterPreSpawned, ClearPreSpawned}
}