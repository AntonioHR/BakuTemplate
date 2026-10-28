using System;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace BakuEngine.Vfx
{
	[RequireComponent(typeof(Light2D))]
	public class MatchLightToCollider : ScriptFor<Collider2D>
	{
		private Light2D _light2D;


		protected override void OnInit()
		{
			_light2D = GetComponent<Light2D>();
		}

		private void Start()
		{
			Apply();
		}

		private void OnValidate()
		{
			if (provider != ProviderType.ByScript)
			{
				if (_light2D == null)
				{
					_light2D = GetComponent<Light2D>();
					if (_light2D == null) return;
				}

				if(TryFind(out var target))
					_light2D.MatchToCollider(target);
			}
		}

		private void Apply()
		{
			_light2D.MatchToCollider(Target);
		}
	}
}