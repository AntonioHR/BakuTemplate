using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Guids;
using PointNSheep.BakuEngine.Inventories;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Wardrobes
{
	public class WardrobePersistenceRunner<T>  where T: ScriptableObject
	{
		private readonly GUIDAssetDatabase<T> _assetDatabase;
		private readonly Dictionary<T, string> _byAsset;

		public WardrobePersistenceRunner(GUIDAssetDatabase<T> assetDatabase)
		{
			_assetDatabase = assetDatabase;
			_byAsset = assetDatabase.allItems.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);
		}

		public SingleSlotWardrobe<T> LoadFromSave(SingleSlotWardrobeSaveData saveData, Inventory<T> inventory)
		{
			return new SingleSlotWardrobe<T>(LoadItem(saveData), inventory);

		}
		
		public T LoadItem(SingleSlotWardrobeSaveData data)
		{
			if (string.IsNullOrEmpty(data.ItemId))
				return null;
			
			if (!_assetDatabase.allItems.TryGetValue(data.ItemId, out var item))
			{
				Debug.LogError($"No Asset found with id {data.ItemId}", _assetDatabase);
			}

			return item;
		}

		public SingleSlotWardrobeSaveData BuildSaveData(SingleSlotWardrobe<T> wardrobe)
		{
			if (!_byAsset.TryGetValue(wardrobe.EquippedItem, out var id))
			{
				Debug.LogError($"No Id found for asset {wardrobe.EquippedItem}, leaving out clear", _assetDatabase);
				id = "";
			}
			
			return new SingleSlotWardrobeSaveData()
			{
				ItemId = id
			};
		}
	}
}