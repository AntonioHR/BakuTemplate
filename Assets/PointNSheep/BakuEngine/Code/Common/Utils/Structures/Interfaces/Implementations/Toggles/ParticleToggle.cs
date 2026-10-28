using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class ParticleToggle : IToggle {
		public ParticleSystem[] targets;
		public ParticleSystem[] targetsInverted;
		public void SetOn(bool value) {
			foreach (var particle in targets)
			{
				SetState(particle, value);
			}
			foreach (var particle in targetsInverted)
			{
				SetState(particle, !value);
			}
		}

		private static void SetState(ParticleSystem particle, bool value)
		{
			if(value)
				particle.Play();
			else {
				particle.Stop();
			}
		}
	}
}