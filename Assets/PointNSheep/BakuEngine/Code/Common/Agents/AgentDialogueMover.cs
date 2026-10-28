using System;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Dialogue;
using UnityEngine;

namespace PointNSheep.BakuEngine.Agents
{
	public class AgentDialogueMover : MonoBehaviour, IDialogueMover
	{
		private FluidBtAgent _agent;
		private FlockingSeeker2D _seeker;
		private IDialogueAnimator _animator;

		private void Awake()
		{
			_agent = GetComponent<FluidBtAgent>();
			_seeker = GetComponent<FlockingSeeker2D>();
			_animator = GetComponent<IDialogueAnimator>();
		}

		public bool IsMoving { get; private set; }
		public void MoveTo(Vector3 target, Action<bool> callback, float? speed, bool flip, string animation)
		{
			IsMoving = true;
			bool playedAnimation = false;
			if (!string.IsNullOrEmpty(animation))
			{
				playedAnimation = true;
				_animator.Play(animation, looped:true);
			}
			_seeker.DoDialogueMoveTo(target, speed, flip, (result) =>
			{
				IsMoving = false;
				callback.Invoke(result);
				if(playedAnimation)
					_animator.ResetToIdle();
			});
		}

		public void WarpTo(Vector3 position, bool applyZ)
		{
			_seeker.WarpTo(position);
			if (applyZ)
			{
				transform.position = transform.position.WithZ(position.z);
			}
		}

		public void LookAtDirection(Vector3 direcion)
		{
			_seeker.SetLookDirection(direcion);
		}
	}
}