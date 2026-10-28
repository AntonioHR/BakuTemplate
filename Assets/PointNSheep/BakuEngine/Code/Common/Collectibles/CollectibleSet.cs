using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	public class CollectibleSet : ICollectibleSet
	{
		public bool Included { get; }
		private readonly HashSet<string> _collectedItemIds;
		private readonly CollectibleSetAsset _asset;
		private readonly List<CollectibleItem> _collectibles;

		public CollectibleSet(CollectibleSetAsset asset, CollectibleSetSaveData saveData, bool included)
		{
			Included = included;
			_asset = asset;
			_collectedItemIds = new HashSet<string>(saveData.collectedItemIds);
			_collectibles = asset.collectibles.Select(c=>new CollectibleItem(this, c.id)).ToList();
		}
		public IReadOnlyList<CollectibleItem> Collectibles => _collectibles;


		public bool IsCollected(string itemId)
		{
			return _collectedItemIds.Contains(itemId);
		}
		public void Collect(string itemId)
		{
			Debug.Assert(_asset.collectibles.Any(i => i.id == itemId));
			_collectedItemIds.Add(itemId);
		}

		public CollectibleItem GetItem(string pickupItemId)
		{
			return _collectibles.First(c=>c.Id == pickupItemId);
		}

		public IEnumerable<string> CollectedItemIds => _collectedItemIds;
		public int CollectedItemsCount => _collectedItemIds.Count;
	}
}