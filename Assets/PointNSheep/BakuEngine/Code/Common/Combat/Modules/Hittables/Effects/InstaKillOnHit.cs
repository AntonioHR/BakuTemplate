using System;
using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Hittables
{
	[RequireComponent(typeof(Hittable))]
	public class InstaKillOnHit : ScriptFor<Health>
	{
		public string requiredTag;
		private Hittable _hittable;

		protected override void OnInit()
		{
			_hittable = GetComponent<Hittable>();
			_hittable.TookHit += OnHit;
		}

		private void OnDestroy()
		{
			if (_hittable != null)
			{
				_hittable.TookHit -= OnHit;
			}
		}

		private void OnHit(Hitter obj)
		{
			if (!string.IsNullOrEmpty(requiredTag) && obj.gameObject.CompareTag(requiredTag))
				return;

			Target.TakeLethalDamage();
		}
	}
}