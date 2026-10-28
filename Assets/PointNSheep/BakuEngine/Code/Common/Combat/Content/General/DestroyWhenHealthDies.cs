using PointNSheep.BakuEngine.Combat.CombatStats;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Combat
{
	public class DestroyWhenHealthDies : ScriptFor<Health>
	{
		public float delay;

		protected override void OnInit()
		{
			Target.Died += OnDead;
		}

		private void OnDead(Health health)
		{
			Target.Died -= OnDead;
			Destroy(gameObject, delay);
		}
	}
}