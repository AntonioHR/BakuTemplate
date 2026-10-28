using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace BakuEngine.Vfx
{
	[RequireComponent(typeof(ParticleSystem))]
	public class MatchParticleToCollider : ScriptFor<Collider2D>
	{
		public bool controlEmission;
		[ShowIf(nameof(controlEmission))]
		public float emissionPerSize = 5;
		public bool controlBurstEmission;
		[ShowIf(nameof(controlBurstEmission))]
		public float burstParticlesPerSize = 5;
		private ParticleSystem _particleSystem;


		protected override void OnInit()
		{
			_particleSystem = GetComponent<ParticleSystem>();
			Apply();
		}
		
		private void Apply()
		{
			Debug.Assert(Target != null, this);
			var bounds = Target.bounds;
			var shape = _particleSystem.shape;
			
			shape.position = Target.offset;
			shape.scale = bounds.size;
			var emission = _particleSystem.emission;
			var sizeAvg = (bounds.size.x + bounds.size.y) / 2;
			if (controlEmission)
			{
				emission.rateOverTime = emissionPerSize * sizeAvg;
			}

			if (controlBurstEmission)
			{
				var burst = emission.GetBurst(0);
				burst.count = 1 + burstParticlesPerSize * sizeAvg;
				emission.SetBurst(0, burst);
			}
		}
	}
}