using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Inventories;

namespace PointNSheep.BakuEngine.Wardrobes
{
	public class SingleSlotWardrobe <T>
	{
		public Action<T> EquippedItemChanged;
		private readonly Inventory<T> _inventory;

		public SingleSlotWardrobe(T loadItem, Inventory<T> inventory)
		{
			EquippedItem = loadItem;
			_inventory = inventory;
		}

		public IEnumerable<T> AllOptions => _inventory.UnlockedItems;

		public T EquippedItem { get; private set; }

		public void Equip(T item)
		{
			EquippedItem = item;
			EquippedItemChanged?.Invoke(item);
		}
	}
}