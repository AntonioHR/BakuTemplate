using PointNSheep.BakuEngine.Utils;
using Unity.Cinemachine;
using UnityEngine;

namespace PointNSheep.BakuEngine.ScreenShake
{
	[RequireComponent(typeof(CinemachineImpulseSource))]
	public class LoopedScreenShake : MonoBehaviour
	{
		public float force = .1f;
		private CinemachineImpulseSource _impulseSource;
		private float _duration;
		private Timer _timer;
		private bool _started;

		private void Start()
		{
			_impulseSource = GetComponent<CinemachineImpulseSource>();
			_duration = _impulseSource.ImpulseDefinition.ImpulseDuration * .75f;
			StartImpulse();
			_started = true;
		}
		private void OnEnable()
		{
			if(_started)
				StartImpulse();
		}
		private void Update()
		{
			if(_timer.CountdownOver)
				StartImpulse();
		}

		private void StartImpulse()
		{
			_impulseSource.GenerateImpulse(force);
			_timer = Timer.CreateWithCountdown(_duration);
		}
	}
}