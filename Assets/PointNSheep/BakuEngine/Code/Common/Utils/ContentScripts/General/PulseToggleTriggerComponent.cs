using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils.General
{
	public class PulseToggleTriggerComponent : MonoBehaviour
	{
		public float duration = 1;
		public BakuToggleBase[] targets;
		private Count _isShown;
		
		public void Ping()
		{
			TriggerAsync().FireAndForget();
		}

		private async Awaitable TriggerAsync()
		{
			if(this == null)
				return;
			
			if (_isShown.CountUp())
				SetTo(true);

			await Awaitable.WaitForSecondsAsync(duration);
			
			if(this == null)
				return;
			
			if(_isShown.CountDown())
				SetTo(false);
		}

		private void SetTo(bool v)
		{
			foreach (var t in targets)
			{
				t.SetState(v);
			}
		}
	}
}