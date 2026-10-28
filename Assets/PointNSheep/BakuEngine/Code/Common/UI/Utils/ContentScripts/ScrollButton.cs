using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PointNSheep.BakuEngine.UI
{
	public class ScrollButton : ScriptFor<ScrollCenterer>, IPointerDownHandler, IPointerUpHandler
	{
		public Vector2 direction = Vector2.up;
		public float step = 100;
		public float stepsPerSecondWhenHeld = 1;
		public float holdDelay = .5f;
		private bool _held;
		// private IntervalTimer _stepTimer;
		private Timer _holdTimer;

		protected override void OnInit()
		{
			// _stepTimer = IntervalTimer.CreateAvailable(1 / stepsPerSecondWhenHeld);
			_holdTimer = Timer.CreateStopped();
		}


		private void Update()
		{
			if (_holdTimer.CountdownOver && _held)
			{
				float movePerSecond = stepsPerSecondWhenHeld * step;
				Target.MoveAbsolute(direction * (movePerSecond * Time.deltaTime));
			}
			// if (_held && _stepTimer.Check())
			// {
			//     Target.MoveAbsolute(direction * step);
			// }
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			_held = true;
			// _stepTimer.ResetToDelay(holdDelay);
			_holdTimer.StartCountdown(holdDelay);
            
			Target.MoveAbsolute(direction * step);
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			_holdTimer.ClearAndStop();
			_held = false;
		}
	}
}