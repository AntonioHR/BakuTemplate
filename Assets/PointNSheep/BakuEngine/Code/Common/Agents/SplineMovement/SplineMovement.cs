using System;
using System.Collections.Generic;
using System.Linq;
using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Trees;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Splines;

namespace PointNSheep.BakuEngine.Agents
{
	public class SplineMovement
	{
		private readonly FlockingSeeker2D _seeker;
		private readonly SplineMovementState _state;
		private readonly SplineMovementParameters _parameters;

		public SplineMovement(FlockingSeeker2D seeker, SplineMovementParameters parameters)
		{
			_seeker = seeker;
			_parameters = parameters;
			_state = new SplineMovementState();
		}

		public GameObject SeekerGameObject => _seeker.gameObject;

		public BehaviorTreeBuilder MoveToNextNode(BehaviorTreeBuilder builder)
		{
			return builder
				.Sequence("moveSequence")
					.Do("Set Target", SetNextTarget)
					.Do("Wait Until Reached", WaitReached)
					.Do("Reset Timer", ResetCountdown)
					.Do("Wait after reached", () => _state.WaitTime.WaitForCountdown())
					.WaitTime(_parameters.WaitTimeRegular)
				.End();
		}

		public TaskStatus ResetCountdown()
		{
			_state.WaitTime = Timer.CreateWithCountdown(_state.IsOnExtremity ? _parameters.WaitTimeRegularExtremities : _parameters.WaitTimeRegular);
			return TaskStatus.Success;
		}
		public TaskStatus WaitReached() {
			return _seeker.WaitReachedTarget();
		}
		public TaskStatus SetNextTarget()
		{
			var spline = _parameters.Spline;
			bool startingUp = _state.TargetNodeIndex == null;
			if (startingUp)
			{
				_state.TargetNodeIndex = GetStartingIndex();
				_state.ReturningPingPong = _state.TargetNodeIndex == spline.Count - 1;
			}
			switch (_parameters.Mode)
			{
				case SplinePathMode.Loop:
					_state.TargetNodeIndex++;
					_state.TargetNodeIndex %= spline.Count;
					break;
				case SplinePathMode.PingPong:
					_state.TargetNodeIndex += _state.ReturningPingPong ? -1 : 1;
					_state.IsOnExtremity = _state.TargetNodeIndex == 0 || _state.TargetNodeIndex == spline.Count - 1; 
					if (_state.IsOnExtremity)
					{
						_state.ReturningPingPong = !_state.ReturningPingPong;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
			
			var targetKnot = spline.Knots.ElementAt(_state.TargetNodeIndex.Value);
			var targetPos =  _parameters.SplineContainer.CalculateKnotPos(targetKnot);
			Debug.DrawLine(_seeker.transform.position, targetPos.To3D(_seeker.transform.position.z), Color.chartreuse, 5);
			_seeker.SetTarget(targetPos);
			_seeker.SetToApproachMode(0);

			return  TaskStatus.Success;
			

			int GetStartingIndex()
			{
				IEnumerable<(int i, Vector2 pos)> positions = spline.Knots.Select((k, i) =>
				{
					var knotPos = _parameters.SplineContainer.CalculateKnotPos(k);
					Debug.DrawLine(_seeker.transform.position, knotPos, Color.brown);
					Debug.Log($"Knot {i} at {knotPos}, distance is {Vector2.Distance(_seeker.transform.position, knotPos)}");
					return (i, knotPos);
				});
				var closest = positions.WithMinValue(e => Vector2.Distance(_seeker.transform.position, e.pos));
				Debug.DrawLine(_seeker.transform.position, closest.pos, Color.greenYellow);
				Debug.Log($"Closest Index was {closest.i}");
				return closest.i % spline.Count;
			}

		}
	}
}