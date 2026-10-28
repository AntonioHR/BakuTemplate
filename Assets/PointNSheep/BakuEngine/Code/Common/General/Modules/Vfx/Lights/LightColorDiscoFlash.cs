using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace BakuEngine.Vfx
{
	[RequireComponent(typeof(Light2D))]
	public class LightColorDiscoFlash : MonoBehaviour
	{
		public bool startAtRandomColor = false;
		public float timePerColor = 1;
		public Color[] colors = { Color.white };
		private Timer _timer;
		private Light2D _light;
		private int _offset = 0;

		private void Start()
		{
			_light = GetComponent<Light2D>();
			_timer = Timer.CreateAndStart();
			if(startAtRandomColor)
				_offset = UnityEngine.Random.Range(0, colors.Length);
		}

		private void Update()
		{
			var timeSteps = Mathf.RoundToInt(_timer.ElapsedSeconds/timePerColor);
			int index = (timeSteps + _offset) % colors.Length;
			_light.color = colors[index];
		}

		private void OnValidate()
		{
			if(startAtRandomColor)
				GetComponent<Light2D>().color = colors[UnityEngine.Random.Range(0, colors.Length)];
			else
			{
				GetComponent<Light2D>().color = colors[0];
			}
		}
	}
}