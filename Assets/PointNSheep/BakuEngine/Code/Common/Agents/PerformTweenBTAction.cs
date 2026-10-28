using System;
using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Tasks.Actions;
using DG.Tweening;
using Febucci.UI.Effects;
using UnityEngine;
using Tween = DG.Tweening.Tween;

namespace PointNSheep.BakuEngine.Agents
{
	public class PerformTweenBTAction : ActionBase {
		
		private readonly Func<Tween> _tweenBuilder;
		private Tween _tween;
		private bool _completed = true;

		public PerformTweenBTAction(Func<Tween> tweenBuilder)
		{
			_tweenBuilder = tweenBuilder;
		}

		protected override void OnStart()
		{
			_completed = false;
			_tween = _tweenBuilder.Invoke().SetAutoKill(false);
		}

		protected override void OnExit()
		{
			if(_tween.IsActive())
				_tween.Kill();
		}

		protected override TaskStatus OnUpdate ()
		{
			if (_tween.IsComplete())
			{
				_completed = true;
				return TaskStatus.Success;
			}

			if (!_tween.IsActive() && !_completed)
				return TaskStatus.Failure;


			return TaskStatus.Continue;
		}
	}
}