using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class LerpDashState : DashStateBase {
		private Timer _dashTimer;
		private RigidbodyType2D _startType;
		private Vector3 _startPosition;
		private Vector3 _endPosition;

		public override Vector2 Velocity => Speed * Direction;

		public LerpDashState(Vector2 direction, float? speedOverride, float distance, Action callback, LookBehaviour lookBehaviour = LookBehaviour.LookForward) 
			: base(direction, speedOverride, distance, callback,  lookBehaviour)
		{
		}
		protected override void Begin() {
			base.Begin();
			_startPosition = Mover.transform.position;
			_endPosition = _startPosition + Direction.To3D(0) * Distance;
			_startType = Mover.rb.bodyType;
			Mover.rb.bodyType = RigidbodyType2D.Kinematic;
			_dashTimer = Timer.CreateAndStart(Timer.TimeMode.Fixed);
		}
        
		public override void FixedUpdate()
		{
			float t = _dashTimer.ElapsedSeconds / Duration;
			if (t >= 1)
			{
				Mover.transform.position = _endPosition;
				ExitToFree();
			}
			else
			{
				Mover.transform.position = Vector3.Lerp(_startPosition, _endPosition, t);   
			}
		}

		protected override void Stop()
		{
			Mover.rb.bodyType = _startType;
		}
	}
}