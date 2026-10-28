using Febucci.UI.Core;
using FMOD;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace BakuEngine.Vfx
{
	[RequireComponent(typeof(Light2D))]
	public class LightIntensityCurveAnimate : MonoBehaviour
	{
		[FormerlySerializedAs("baseIntensity")]
		public float intensityMultiplier = 1;
		public bool multiplyByLight = true;
		public AnimationCurve curve = AnimationCurve.Linear(0, 0, 1, 1);
		public Lerp.Mode mode;
		public float periodScale = 1;
		public float interval = 0;
		public bool addRandomizer = false;
		
		
		private BaseLightIntensityCalculator _baseLightIntensityCalculator;
		private Timer _timer;
		private Light2D _light;
		private float _curveDuration;

		private void Start()
		{
			_light = GetComponent<Light2D>();
			_curveDuration = curve.CalculateCurveDuration();

			_timer = addRandomizer ? Timer.CreateWithElapsed(Random.value * (TotalDuration + interval)) : Timer.CreateAndStart();
			_baseLightIntensityCalculator = multiplyByLight
				? new BaseLightIntensityCalculator(gameObject)
				: BaseLightIntensityCalculator.Disabled();
		}

		private void OnEnable()
		{
			_baseLightIntensityCalculator?.Refresh();
		}

		private void OnDestroy()
		{
			_baseLightIntensityCalculator?.Dispose();
		}

		public float TotalDuration => periodScale * _curveDuration;

		private void Update()
		{
			_light.intensity = Evaluate(Lerp.GetT(TotalDuration, _timer.ElapsedSeconds, interval, mode));
		}

		private float Evaluate(float t)
		{
			return curve.Evaluate(t * _curveDuration) * 
			             intensityMultiplier * _baseLightIntensityCalculator.BaseLight;
		}

	}
}