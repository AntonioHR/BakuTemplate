using System.Collections.Generic;

namespace PointNSheep.BakuEngine.Collectibles
{
	public interface ICollectibleSet
	{
		IReadOnlyList<CollectibleItem> Collectibles { get; }
		IEnumerable<string> CollectedItemIds { get; }
		int CollectedItemsCount { get; }
		int TotalItemsCount => Collectibles.Count;
		bool IsCollected(string itemId);
		void Collect(string itemId);
		CollectibleItem GetItem(string pickupItemId);
	}
}