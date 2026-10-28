using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Lighting
{
	[CreateAssetMenu(menuName = "BakuEngine/Lighting/TileLightPreset")]
	public class TileLightPresetsAsset : ScriptableObject
	{
		public List<Entry> entries;

		private void OnValidate()
		{
			Ids = entries.Select(e => e.id).ToArray();
		}

		public string[] Ids { get; set; }

		[Serializable]
		public class Entry
		{
			public string id;
			public LightPreset preset;
		}
	}
}