using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Lighting
{
	public static class LightPresetUtils
	{
		public static LightPreset Lerp(LightPreset a, LightPreset b, float t)
		{
			return new LightPreset()
			{
				color = Color.Lerp(a.color, b.color, t),
				intensity = Mathf.Lerp(a.intensity, b.intensity, t),
				falloff = Mathf.Lerp(a.falloff, b.falloff, t),
				falloffStrength =  Mathf.Lerp(a.falloffStrength, b.falloffStrength, t)
			};
		}

		public static void Apply(this Light2D light, LightPreset preset)
		{
			light.color = preset.color;
			light.intensity = preset.intensity;
			light.shapeLightFalloffSize = preset.falloff;
			light.falloffIntensity = preset.falloffStrength;
		}
	}
}