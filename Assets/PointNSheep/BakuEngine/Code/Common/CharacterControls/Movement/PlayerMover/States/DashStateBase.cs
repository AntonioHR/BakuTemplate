using System;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public abstract class DashStateBase : PlayerMoverStateMachine.State
	{
		private readonly Vector2 _direction;
		private readonly float? _speedOverride;
		private readonly Action _callback;
		private readonly float _distance;
		private readonly LookBehaviour _lookBehaviour;

		protected float Speed => _speedOverride ?? Mover.speed;
		protected float Duration => _distance / Speed;
		protected Vector2 Direction => _direction;
		protected float Distance => _distance;

		public DashStateBase(Vector2 direction, float? speedOverride, float distance, Action callback,
			LookBehaviour lookBehaviour)
		{
			this._direction = direction.normalized;
			this._speedOverride = speedOverride;
			this._callback = callback;
			this._distance = distance;
			this._lookBehaviour = lookBehaviour;
		}

		protected override void Begin()
		{
			base.Begin();
            
			var lookDir = GetLookDirection();
			if(lookDir.HasValue)
				Mover.SetLookDirection(lookDir.Value);
            
			PnSDebugging.Log($"Dash started with direction: {_direction}, speed: {Speed}, distance: {_direction}, duration: {Duration}", category:"Movement");
		}

		protected override void End()
		{
			Stop();
			_callback?.Invoke();
		}

		protected virtual void Stop()
		{
		}
		public override void CancelDash() {
			ExitToFree();
		}

		protected Vector2? GetLookDirection() {

			switch (_lookBehaviour) {

				case LookBehaviour.None:
					return null;
				case LookBehaviour.LookForward:
					return  _direction;
				case LookBehaviour.LookAway:
					return -_direction;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		public enum LookBehaviour {
			None,
			LookForward,
			LookAway
		}
	}
}