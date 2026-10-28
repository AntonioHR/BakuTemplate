using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Interactables;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.Hittables
{
	public abstract class ToggledContinuousHitEffect<T> : ContinuousHitEffect<T> where T : MonoBehaviour
	{
		public ToggledContinuousHitEffect(ContinuousHitter hitter) : base(hitter)
		{
			
		}

		protected override void OnTouchesChanged()
		{
			var previous = new List<T>(ActiveTargets);
			base.OnTouchesChanged();
			var removed = previous.Except(ActiveTargets);
			var added = ActiveTargets.Except(previous);
			foreach (var rem in removed)
			{
				OnRemove(rem);
			}

			foreach (var add in added)
			{
				OnAdd(add);
			}
		}

		protected abstract void OnAdd(T target);

		protected abstract void OnRemove(T target);
	}
}