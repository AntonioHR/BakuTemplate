using UnityEngine;

namespace PointNSheep.BakuEngine.Inventories
{
	public class CollectState
	{
		public int Amount;
		public bool EverCollected;

		public bool Unlocked => EverCollected;

		public static CollectState NewItemCollected(int amount = 1)
		{
			return new CollectState()
			{
				Amount = amount,
				EverCollected = true
			};
		}

		public static CollectState Empty()
		{
			return new CollectState()
			{
				Amount = 0,
				EverCollected = false
			};
		}
	}
}