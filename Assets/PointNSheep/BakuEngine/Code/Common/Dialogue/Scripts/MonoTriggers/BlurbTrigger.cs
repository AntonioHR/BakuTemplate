using PointNSheep.BakuEngine.Dialogue;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep
{
	public class BlurbTrigger : BakuTriggerBase
	{
		//Inspector Fields
		[SerializeField] private BlurbGroup blurbGroupOverride;
		[SerializeField] private string id;
		[SerializeField] private int priority;
		[SerializeField] private bool interrupt = false;
		[SerializeField] private bool neverDiscard = false;
		[SerializeField] private float triggerCooldown = 1;
		//Private Fields
		[Inject]
		private IInstantiator _instantiator;
		private BlurbGroup _blurbGroup;
		private Timer _timer;

		protected override void OnAwake()
		{
			base.OnAwake();
			_blurbGroup = blurbGroupOverride != null ? blurbGroupOverride : GetComponentInParent<BlurbGroup>();
			_timer = Timer.CreateWithInfiniteElapsed();
			if (_blurbGroup == null)
			{
				_blurbGroup = _instantiator.InstantiateComponent<BlurbGroup>(gameObject);
			}
		}

		protected override void OnTriggered()
		{
			if (_timer.CountdownOver)
			{
				_blurbGroup.BlurbTriggered(id, priority, interrupt, insistent:neverDiscard);
				_timer.StartCountdown(triggerCooldown);
			}
		}
	}
}