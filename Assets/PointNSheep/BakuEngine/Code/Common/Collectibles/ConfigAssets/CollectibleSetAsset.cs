using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Guids;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	[CreateAssetMenu(menuName = "BakuEngine/Collectibles/Collectible Set")]
	public class CollectibleSetAsset : ScriptableObject
	{
		public enum CollectibleType
		{
			Regular,
			Special
		}

		[ReadOnly][SerializeField]
		private string guid;
		[TableList]
		public List<CollectibleDefinition> collectibles;
		
		public string Guid => guid;

		private void OnValidate()
		{
			UpdateGUID();
			
			Debug.Assert(collectibles.Select(c=>c.id).Distinct().Count() == collectibles.Count, "itemIds must be unique");
		}

		protected void UpdateGUID()
		{
			this.TryGetAssetGUID(ref guid);
		}
		[Serializable]
		public class CollectibleDefinition
		{
			public string id;
			public CollectibleType type; 
		}
	}
}