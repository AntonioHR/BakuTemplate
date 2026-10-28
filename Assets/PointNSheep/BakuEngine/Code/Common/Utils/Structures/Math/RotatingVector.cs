using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class RotatingVector
	{
		public Vector2 Value => _currentValue * TargetValue.magnitude;
		public Vector2 TargetValue { get; set; } = Vector2.right;
		private Vector2 _currentValue = Vector2.right;
		private float _rotationSpeed;
		public bool SpeedOffsetEnabled { get; set; } 

		private const float MaxSpeedOffset = 30;
		private const float RegularSpeedOffset = 15;
		private const float SpeedOffsetMultiplier = 5;

		public RotatingVector(float rotationSpeed, bool speedOffsetEnabled = true)
		{
			_rotationSpeed = rotationSpeed;
			SpeedOffsetEnabled = speedOffsetEnabled;
		}

		public void SetSpeed(float rotationSpeed)
		{
			_rotationSpeed = rotationSpeed;
		}

		public void ForceValueTo(Vector2 value)
		{
			TargetValue = value;
			_currentValue = value;
		}

		public void Update()=> Update(Time.deltaTime);
		public void Update(float deltaTime)
		{   
			float angle = TargetValue.ToAngle();
			float curAngle = _currentValue.ToAngle();
			float speed = SpeedOffsetEnabled ? GetSpeedWithOffset() : _rotationSpeed;
			curAngle = Mathf.MoveTowardsAngle(curAngle, angle, speed * deltaTime);
			_currentValue = curAngle.AngleToUnitVector();

			float GetSpeedWithOffset()
			{
				float offset = Mathf.Abs(Mathf.DeltaAngle(angle, curAngle));

				var speedBump = Mathf.InverseLerp(RegularSpeedOffset, MaxSpeedOffset, offset);
				speed = _rotationSpeed * (1 + speedBump * SpeedOffsetMultiplier);
				return speed;
			}
		}

		public bool TrySetTarget(Vector2 target, float angleTolerance)
		{
			float angle =  TargetValue.ToAngle();
			float curAngle = target.ToAngle();

			if (Mathf.Abs(Mathf.DeltaAngle(angle, curAngle)) > angleTolerance)
			{
				TargetValue = target;
				return true;
			}

			return false;
		}
	}
}