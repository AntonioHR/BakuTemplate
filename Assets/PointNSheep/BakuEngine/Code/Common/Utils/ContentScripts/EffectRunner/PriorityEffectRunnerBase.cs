using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Dialogue;
using PointNSheep.BakuEngine.Utils;

namespace BakuEngine.Vfx
{
	public abstract class PriorityEffectRunnerBase<TElement, TEffect> where TEffect:PriorityEffect<TElement>
	{
		private readonly List<TEffect> _awaitingEffects = new List<TEffect>();
		public TEffect ActiveEffect { get; private set; }
		public RequestHandle AddEffect(TElement element, int priority, bool interrupt)
		{
			var effect = BuildEffect(element, priority, interrupt);
			_awaitingEffects.Add(effect);
			
			RefreshTopEffect();

			return new RequestHandle(()=>TryCancel(effect));
		}

		protected abstract TEffect BuildEffect(TElement element, int priority, bool interrupt);
		protected abstract bool CheckFinished(TEffect effect);
		protected virtual void OnRun(TEffect nextEffect) {}

		protected virtual void OnEffectStopped(TEffect effect) { }

		public void Update()
		{
			if (ActiveEffect != null)
			{
				if (CheckFinished(ActiveEffect))
				{
					StopActiveEffect(false);
				}

				RefreshTopEffect();
				if(ActiveEffect != null)
					Update(ActiveEffect);
			}
		}


		private void CleanupFinishedEffects()
		{
			var toRemove = _awaitingEffects.Where(CheckFinished).ToList();
			foreach (var e in toRemove)
			{
				e.Stop(cancel:true);
				_awaitingEffects.Remove(e);
			}
		}

		protected abstract void Update(TEffect activeEffect);

		private void OnEffectAdded()
		{
			RefreshTopEffect();
		}
		private void TryCancel(TEffect priorityEffect)
		{
			if (priorityEffect == ActiveEffect)
			{
				StopActiveEffect(isCancel: true);
				RefreshTopEffect();
			}
		}

		private void StopActiveEffect(bool isCancel)
		{
			TEffect priorityEffect;
			ActiveEffect.Stop(isCancel);
			OnEffectStopped(ActiveEffect);
			ActiveEffect = null;
		}

		private void RefreshTopEffect()
		{
			CleanupFinishedEffects();
			var nextEffect = GetNextEffect();
			if(nextEffect != null)
			{
				_awaitingEffects.Remove(nextEffect);
				Run(nextEffect);
			}
		}

		private void Run(TEffect nextEffect)
		{
			nextEffect.Run();
			if(ActiveEffect != null && ActiveEffect.Running)
			{
				ActiveEffect.Pause();
				_awaitingEffects.Add(ActiveEffect);
			}
			ActiveEffect = nextEffect;
			OnRun(nextEffect);
		}

		private TEffect GetNextEffect()
		{
			if (ActiveEffect == null && _awaitingEffects.Any())
			{
				return GetTopEffect();
			} else if (ActiveEffect != null && _awaitingEffects.Any())
			{
				return GetTopInterruptingEffect();
			}
			return null;
		}
		private TEffect GetTopInterruptingEffect()
		{
			return _awaitingEffects.Where(r => r.Priority > ActiveEffect.Priority && r.CanInterrupt)
				.WithMaxValue(r => r.Priority);
		}
		private TEffect GetTopEffect()
		{
			return _awaitingEffects.WithMaxValue(r => r.Priority);
		}

	}
	public abstract class PriorityEffectRunner<TElement> : PriorityEffectRunnerBase<TElement, PriorityEffect<TElement>>
	{
		protected override PriorityEffect<TElement> BuildEffect(TElement element, int priority, bool interrupt)
		{
			return new PriorityEffect<TElement>(element, priority, interrupt);
		}
	}
}