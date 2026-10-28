using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Interactables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Hittables
{
	public abstract class ContinuousHitEffect : IDisposable
	{
		public readonly List<Func<Hittable, bool>> Checks = new List<Func<Hittable, bool>>();
		protected readonly ContinuousHitter Hitter;

		public ContinuousHitEffect(ContinuousHitter hitter)
		{
			Hitter = hitter;
			Hitter.TouchesChanged += OnTouchesChanged;
		}

		public void Dispose()
		{
			Hitter.TouchesChanged -= OnTouchesChanged;
		}

		public abstract void Update();
		

		protected abstract void OnTouchesChanged();
	}
	
	public abstract class ContinuousHitEffect<T> : ContinuousHitEffect
	{
		protected List<T> ActiveTargets = new List<T>();

		public ContinuousHitEffect(ContinuousHitter hitter) : base(hitter)
		{
		}

		protected override void OnTouchesChanged()
		{
			var hittables = Hitter.InTouch;
			if(Checks.Any())
				hittables = hittables.Where(t => Checks.All(c => c(t)));
			ActiveTargets = hittables.Select(t => t.GetComponentOrOwner<T>()).Where(t=>t!= null).Distinct().ToList();
		}
	}
}