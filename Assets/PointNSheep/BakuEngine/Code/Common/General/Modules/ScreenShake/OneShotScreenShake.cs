using PointNSheep.BakuEngine.Utils;
using Unity.Cinemachine;
using UnityEngine;

namespace PointNSheep.BakuEngine.ScreenShake
{
	[RequireComponent(typeof(CinemachineImpulseSource))]
	public class OneShotScreenShake : BakuTriggerBase
	{
		public float force = .1f;
		public bool unattachAndDestroy = false;
		private CinemachineImpulseSource _impulseSource;

		protected override void OnAwake()
		{
			_impulseSource = GetComponent<CinemachineImpulseSource>();
		}

		protected override void OnTriggered()
		{
			if (unattachAndDestroy)
			{
				transform.SetParent(null);
				Destroy(gameObject, _impulseSource.ImpulseDefinition.ImpulseDuration);
			}

			_impulseSource.GenerateImpulse(force);
		}

	}
}