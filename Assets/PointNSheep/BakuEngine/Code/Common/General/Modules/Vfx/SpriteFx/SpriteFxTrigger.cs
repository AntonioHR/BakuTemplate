using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace BakuEngine.Vfx
{
	public class SpriteFxTrigger : BakuTriggerBase
	{
		public SpriteFxComponent target;
		public int priority;
		public bool interrupt = true;
		public SpriteFxAnimation fxAnimation;

		public float EffectDuration => fxAnimation.ExecutionDuration;
		
		private RequestHandle _handle;
		protected override void OnTriggered()
		{
			if (_handle != null)
			{
				_handle.Dispose();
				_handle = null;
			}
			_handle = target.RequestAnimation(fxAnimation, priority, interrupt);
		}

		private void OnDestroy()
		{
			_handle?.Dispose();
		}
	}
}