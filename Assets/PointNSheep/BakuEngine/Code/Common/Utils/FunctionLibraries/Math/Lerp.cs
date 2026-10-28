using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public static class Lerp
	{
		public enum Mode{ Loop, PingPong }
        
		public static float GetT(float period, float elapsedSeconds, Mode mode)
		{
			return GetT(period, elapsedSeconds, 0, mode);
		}
		public static float GetT(float period, float elapsedSeconds, float interval, Mode mode)
		{
			switch (mode)
			{
				case Mode.Loop:
					float loopDuration = period + interval;
					return Mathf.Clamp01(elapsedSeconds % loopDuration / period);
				case Mode.PingPong:
					float roundTripPeriod = period * 2;
					float roundTripWithInterval = roundTripPeriod + interval;
					float t = elapsedSeconds % roundTripWithInterval / roundTripPeriod;
					t = Mathf.Clamp01(t);
					if (t <= 0.5f)
						return Mathf.InverseLerp(0f, 0.5f, t);
					else
					{
						return Mathf.InverseLerp(1, .5f, t);
					}
				default:
					throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
			}
		}
	}
}