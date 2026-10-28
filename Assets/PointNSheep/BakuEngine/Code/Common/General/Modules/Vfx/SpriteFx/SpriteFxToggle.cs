using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace BakuEngine.Vfx
{
	public class SpriteFxToggle : BakuToggleBase
	{
		public SpriteFxComponent target;
		public int priority;
		public bool interrupt = true;
		public SpriteFxAnimation fxAnimation;
		
		private RequestHandle _handle;

		protected override void Refresh(bool value)
		{
			if (value)
			{
				Debug.Assert(_handle == null);
				_handle = target.RequestAnimation(fxAnimation, priority, interrupt);
			}
			else if(_handle != null)
			{
				_handle.Dispose();
				_handle = null;
			}
		}

		private void OnDestroy()
		{
			_handle?.Dispose();
		}
	}
}