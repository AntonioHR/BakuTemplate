using System.Collections.Generic;
using UnityEngine;

namespace BakuEngine.Vfx
{
	public class ColliderMatchInitializer : MonoBehaviour
	{
		public List<MatchParticleToCollider> particles;
		public List<MatchLightToCollider> lights;
		private Collider2D _collider;

		private void Start()
		{
			_collider = GetComponent<Collider2D>(); 
			foreach (var p in particles)
			{
				if(p!= null)
					p.Init(_collider);
			}
			foreach (var l in lights)
			{
				if(l!= null)
					l.Init(_collider);
			}
		}
	}
}