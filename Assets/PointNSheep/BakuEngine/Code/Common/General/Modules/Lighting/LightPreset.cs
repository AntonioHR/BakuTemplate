using System;
using TriInspector;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Lighting
{
	[DeclareHorizontalGroup("preset_info")]
	[Serializable]
	public class LightPreset
	{
		[GroupNext("preset_info")]
		[HideLabel]
		public Color color = Color.white;
		[LabelWidth(60)]
		public float intensity = 1;
		[LabelWidth(60)]
		public float falloff = 1;
		[LabelWidth(60)]
		public float falloffStrength = 1;

		public static LightPreset FromLight(Light2D light)
		{
			return new LightPreset()
			{
				color = light.color,
				intensity = light.intensity,
				falloff = light.shapeLightFalloffSize,
				falloffStrength =  light.falloffIntensity
			};
		}
	}
}