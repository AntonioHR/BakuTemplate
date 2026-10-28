using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	public class NullCollectibleSet : ICollectibleSet
	{
		public IReadOnlyList<CollectibleItem> Collectibles { get; } = new List<CollectibleItem>();
		public IEnumerable<string> CollectedItemIds { get; } = Enumerable.Empty<string>();
		public int CollectedItemsCount => 0;

		public bool IsCollected(string itemId)
		{
			return false;
		}

		public void Collect(string itemId)
		{
			Debug.LogError($"Collecting Item {itemId} on a Null Collectible Set. This does nothing. Make sure your chapter has a set");
		}

		public CollectibleItem GetItem(string pickupItemId)
		{
			return null;
		}
	}
}