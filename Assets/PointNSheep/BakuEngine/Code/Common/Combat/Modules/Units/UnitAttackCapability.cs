using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Units
{
	public class UnitAttackCapability : MonoBehaviour
	{
		private const float SpawnGracePeriod = 1.5f;
		private CombatUnit _unit;
		public float attackSpeed = .75f;
		[ShowInInspector]
		private float AttackInterval => 1 / attackSpeed;

		public Timer lastAttackTimer = Timer.CreateWithInfiniteElapsed();

		private void Awake()
		{
			_unit = GetComponent<CombatUnit>();
		}

		public bool AttackAvailable => _unit.IsFree && lastAttackTimer.CountdownOver && _unit.TimeAlive > SpawnGracePeriod;
		public void BeginAttackCountdown() {
			lastAttackTimer.StartCountdown(AttackInterval);
		}

	}
}