using System.Collections.Generic;
using PointNSheep.BakuEngine.Common.Core;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	[CreateAssetMenu(menuName = "BakuEngine/Collectibles/Service Configs")]
	public class CollectibleServiceConfigs : BakuConfigs
	{
		public List<CollectibleSetAsset> sets;
	}
}