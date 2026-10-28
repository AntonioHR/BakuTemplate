using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Combat.Hittables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Content.ContinuousHitEffects
{
	public class ContinuousDamageEffect : ContinuousHitEffect<Health>
	{
		private readonly float _dps;
		public ContinuousDamageEffect(ContinuousHitter hitter, float dps) : base(hitter)
		{
			_dps = dps;
		}

		public override void Update()
		{
			foreach (var target in ActiveTargets)
			{
				target.TakeDamage(_dps * Time.deltaTime);
			}
		}
	}
}