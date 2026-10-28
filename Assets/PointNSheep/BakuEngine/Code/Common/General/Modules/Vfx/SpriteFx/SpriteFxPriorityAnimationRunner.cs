using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace BakuEngine.Vfx
{
	public class SpriteFxPriorityAnimationRunner : PriorityEffectRunner<SpriteFxAnimation>
	{
		private readonly SpriteFx _fx;

		public SpriteFxPriorityAnimationRunner(SpriteFx fx)
		{
			_fx = fx;
		}

		protected override bool CheckFinished(PriorityEffect<SpriteFxAnimation> effect)
		{
			return effect.TimeSinceCreation > effect.Element.ExecutionDuration;
		}

		protected override void OnEffectStopped(PriorityEffect<SpriteFxAnimation> effect)
		{
			_fx.Reset();
		}

		protected override void Update(PriorityEffect<SpriteFxAnimation> activeEffect)
		{
			var state = ActiveEffect.Element.GetState(ActiveEffect.TimeRunning);
			_fx.SetState(state);
		}
	}
}