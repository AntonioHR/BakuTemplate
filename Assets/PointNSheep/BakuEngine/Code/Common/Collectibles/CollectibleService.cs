using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Guids;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	// [SessionService]
	public class CollectibleService : PersistentBakuService<CollectiblesSaveData, CollectibleServiceConfigs>
	{
		private ICollectibleSet _nullSet;
		private ByChapterCollectibleSetValidator _byChapterCollectibleSetValidator;
		private readonly Dictionary<CollectibleSetAsset, CollectibleSet> _setsByAsset;
		private readonly CollectibleSet[] _includedSets;

		public CollectibleService(PersistentModuleParameters<CollectiblesSaveData> saveParams, CollectibleServiceConfigs configs, ByChapterCollectibleSetValidator byChapterCollectibleSetValidator) 
			: base(saveParams, configs)
		{
			_byChapterCollectibleSetValidator = byChapterCollectibleSetValidator;
			ValidateAndFixState();
			_setsByAsset = Configs.sets.ToDictionary(s=>s, s=>new CollectibleSet(s, GetSetSaveDataFor(s), included: byChapterCollectibleSetValidator.IsIncludedInGame(s)));
			_nullSet = new NullCollectibleSet();
			_includedSets = _setsByAsset.Select(kvp=>kvp.Value).Where(s => s.Included).ToArray();
		}


		private void ValidateAndFixState()
		{
			Save.allSets ??= new Dictionary<string, CollectibleSetSaveData>();
		}

		public CollectibleItem GetCollectibleItem(CollectiblePickup pickup)
		{
			Debug.Assert(pickup != null);
			var set = GetSetFor(pickup.SetAsset);
			Debug.Assert(set != null);

			return set.GetItem(pickup.itemId);
		}
		public ICollectibleSet GetSetFor(CollectibleSetAsset setAsset)
		{
			if (setAsset == null)
			{
				Debug.LogError("CollectibleSetAsset is null. This won't break progress, but causes the collectibles to not work properly");
				return _nullSet;
			}

			Debug.Assert(_setsByAsset.ContainsKey(setAsset), $"Set {setAsset} is missing from CollectibleService configs. Please add it ", Configs);
			return _setsByAsset[setAsset];
		}

		private CollectibleSetSaveData GetSetSaveDataFor(CollectibleSetAsset setAsset)
		{
			if (Save.allSets.TryGetValue(setAsset.Guid, out var data))
			{
				return data;
			}
			
			return new CollectibleSetSaveData();
		}


		public override CollectiblesSaveData GenerateSaveData()
		{
			return new CollectiblesSaveData
			{
				allSets = _setsByAsset.ToDictionary(kvp=>kvp.Key.Guid, 
					kvp=>new CollectibleSetSaveData
					{
						collectedItemIds = new List<string>(kvp.Value.CollectedItemIds.ToList())
					})
			};
		}
		
		
		public float GetCollectionProgress()
		{
			int totalCollectibles = _includedSets.Sum(s=>s.Collectibles.Count);
			int totalCollected = _includedSets.Sum(s => s.CollectedItemsCount);

			return (float)totalCollected / totalCollectibles;

		}

		public CollectibleSet GetSetFromAsset(CollectibleSetAsset chapterCollectibleSetAsset)
		{
			return _setsByAsset[chapterCollectibleSetAsset];
		}
	}
}