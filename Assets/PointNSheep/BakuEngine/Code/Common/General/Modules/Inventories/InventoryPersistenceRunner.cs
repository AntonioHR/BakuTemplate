using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Guids;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Inventories
{
	public class InventoryPersistenceRunner<T>  where T: ScriptableObject
	{
		private readonly GUIDAssetDatabase<T> _assetDatabase;
		private readonly IReadOnlyDictionary<T, string> _byAsset;

		public InventoryPersistenceRunner(GUIDAssetDatabase<T> assetDatabase)
		{
			_assetDatabase = assetDatabase;
			_byAsset = assetDatabase.allItems.ToDictionary(kvp => kvp.Value, kvp => kvp.Key);
		}

		public Inventory<T> BuildFromSave(InventorySaveData saveData)
		{
			return new Inventory<T>(Load(saveData));
		}
		
		public Dictionary<T, CollectState> Load(InventorySaveData data)
		{
			if (data == null)
				return new Dictionary<T, CollectState>();
			return _assetDatabase.BuildInstancesFromSave(data.Items, 
				(state, item) => state, 
				o => CollectState.Empty());
		}

		public InventorySaveData BuildSaveData(Inventory<T> inventory)
		{
			return new InventorySaveData()
			{
				Items = inventory.States.SafeBuildStateByKeyDictionary(_byAsset)
			};
		}
	}
}