using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Lighting
{
	[RequireComponent(typeof(Light2D))]
	public class PresetBasedLight : MonoBehaviour
	{
		public Action<LightPreset> PresetChanged;
		public float transitionTime = .5f;
		private LightPreset _activePreset;
		private LightPreset _previousPreset;
		private readonly Timer _swapTimer = Timer.CreateWithInfiniteElapsed();
		private Light2D _light;
		private bool _finishedTransition = false;

		private void Awake()
		{
			_light = GetComponent<Light2D>();
			_activePreset = LightPreset.FromLight(_light);
			_previousPreset = LightPreset.FromLight(_light);
		}

		public LightPreset ActivePreset
		{
			get => _activePreset;
			set
			{
				_previousPreset = _activePreset;
				_activePreset = value;
				_swapTimer.Restart();
				PresetChanged?.Invoke(_activePreset);
				_finishedTransition = false;
			}
		}

		private void Update()
		{
			float t = transitionTime > 0 ? _swapTimer.ElapsedSeconds / transitionTime : 1;
			if (t < 1)
			{
				_light.Apply(LightPresetUtils.Lerp(_previousPreset, _activePreset, t));
			} else if (!_finishedTransition)
			{
				_finishedTransition = true;
				_light.Apply(_activePreset);
			}
		}
	}
}