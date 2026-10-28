using System;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Dialogue;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class PlayerMoverDialogueMover : MonoBehaviour, IDialogueMover
	{
		public string defaultAnimation = "idle";
		private PlayerMover _mover;
		private Animator _animator;
        
		public bool IsMoving { get; private set; } 

		private void Awake()
		{
			_mover = GetComponent<PlayerMover>();
			_animator = GetComponent<Animator>();
		}

		public void MoveTo(Vector3 target, Action<bool> callback, float? speed, bool flip, string moveAnimation)
		{
			PnSDebugging.Log($"Executing Character Movement", gameObject, category:"Dialogue");
			IsMoving = true;
			var look = !flip ? DashStateBase.LookBehaviour.LookForward : DashStateBase.LookBehaviour.LookAway;

			bool triggerAnimationReset = false;

			if (!string.IsNullOrEmpty(moveAnimation))
			{
				_animator.Play(moveAnimation);
				triggerAnimationReset = true;
			}

			_mover.PerformLerpMoveTo(target, speed, callback: OnMovementComplete, lookBehaviour: look );

			void OnMovementComplete()
			{
				PnSDebugging.Log($"Character Movement Finshed", gameObject, category:"Dialogue");
				IsMoving = false;
				if (triggerAnimationReset)
				{
					_animator.Play(defaultAnimation);
				}
				callback?.Invoke(true);
			}
		}

		public void WarpTo(Vector3 position, bool applyZ)
		{
			var target = applyZ? position.WithZ(transform.position.z) : position;
			_mover.PlaceAt(target);
		}

		public void LookAtDirection(Vector3 direcion)
		{
			_mover.SetLookDirection(direcion);
		}
	}
}