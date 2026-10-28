using System;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace BakuEngine.Vfx
{
	[RequireComponent(typeof(Light2D))]
	public class LightColorGradientAnimate : MonoBehaviour
	{
		public Gradient gradient = new()
		{
			colorKeys = new[]
			{
				new GradientColorKey(Color.white, 0),
				new GradientColorKey(Color.red, 1)
			}
		};
		public Lerp.Mode mode;
		public float period = 1;
		
		
		private Timer _timer;
		private Light2D _light;

		private void Start()
		{
			_light = GetComponent<Light2D>();
			_timer = Timer.CreateAndStart();
		}

		private void Update()
		{
			
			_light.color = gradient.Evaluate(Lerp.GetT(period, _timer.ElapsedSeconds, mode));
		}

		private void OnValidate()
		{
			if (this.isActiveAndEnabled)
			{
				PnSDebugging.Log($"Refreshing Color {gameObject.name}", gameObject, category:"Debug", Color.red);
				GetComponent<Light2D>().color = gradient.Evaluate(1);
			}
		}
	}
}