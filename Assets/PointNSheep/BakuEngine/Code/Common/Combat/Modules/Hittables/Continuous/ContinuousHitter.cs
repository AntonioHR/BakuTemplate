using System;
using PointNSheep.BakuEngine.Combat.Hittables;
using PointNSheep.BakuEngine.Interactables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Hittables
{
	public class ContinuousHitter : ObjectCheck<Hittable>
	{
		[SerializeField]
		private Hitter.Teams hittableTeams;
		public event Action TouchesChanged;
		public override void OnAwake()
		{
			
		}

		protected override bool IsValid(object obj)
		{
			if (!base.IsValid(obj))
				return false;
			var asHittable = obj as Hittable;
			//This is for checks for other objects
			if (asHittable == null)
				return true;
			
			return (asHittable.team & hittableTeams) != 0;
		}

		protected override void OnTriggered(Hittable target)
		{
			target.OnContinuousTouch(this);
			TouchesChanged?.Invoke();
		}

		protected override void OnExit(Hittable target)
		{
			target.OnContinuousTouchExit(this);
			TouchesChanged?.Invoke();
		}
	}
}