using System.Linq;
using PointNSheep.BakuEngine.IdSets;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Lighting
{
	public class TileLight : MonoBehaviour, IIdSetSource
	{
		public Light2D light2D;
		public TileLightPresetsAsset lightPresets;
		[FromIdSet]
		public string activePreset;
		private void OnValidate()
		{
			Refresh();
		}

		private void Awake()
		{
			Refresh();
		}

		public void Refresh()
		{
			var preset = GetPreset();
			light2D.Apply(preset);
		}

		private LightPreset GetPreset()
		{
			return lightPresets.entries.First(e => e.id == activePreset).preset;
		}

		public string[] GetIds()
		{
			if(lightPresets == null)
				return new string[] { };
			return lightPresets.Ids;
		}
	}
}