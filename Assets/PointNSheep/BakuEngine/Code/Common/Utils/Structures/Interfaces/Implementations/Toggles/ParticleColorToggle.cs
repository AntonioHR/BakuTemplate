using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	[Serializable]
	public class ParticleColorToggle : IToggle {
		public Color upColor = Color.white;
		public Color downColor = Color.white;
		public ParticleSystem[] targets;
		public void SetOn(bool value) {
			foreach (var particle in targets)
			{
				SetState(particle, value);
			}
		}

		private void SetState(ParticleSystem particle, bool value)
		{
			var main = particle.main;
			main.startColor = new ParticleSystem.MinMaxGradient(value ? upColor : downColor);
		}
	}
}