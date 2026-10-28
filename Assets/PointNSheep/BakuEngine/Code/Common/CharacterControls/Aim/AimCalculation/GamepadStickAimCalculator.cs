using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class GamepadStickAimCalculator : AimCalculator
	{
		private readonly InputActionReference _gamePadDirectionRef;
		private readonly Transform _transform;
		private readonly float _gamepadAimDistanceWorld;
		private Vector2 _lastDirection;

		public GamepadStickAimCalculator(InputActionReference gamePadDirectionRef, Transform transform,
			float gamepadAimDistanceWorld)
		{
			_gamePadDirectionRef = gamePadDirectionRef;
			_transform = transform;
			_gamepadAimDistanceWorld = gamepadAimDistanceWorld;
		}

		public override void OnActivated(Vector2 aimDirection)
		{
			RefreshNeutralDirection(aimDirection);
		}

		public void RefreshNeutralDirection(Vector2 readAimDirectionVector)
		{
			_lastDirection = readAimDirectionVector.normalized;
		}

		public override AimInputReading ReadAimDirectionVector()
		{
			var stick = CalculateAnalogInput();
			return new AimInputReading(
				stick.NormalizedDirection, 
				valueMissing: stick.NoStickInput,
				valueFailedChecks: false, 
				valueDisplayable:!stick.ResultIsZero);
		}

		public override AimInputReading ReadAimPointerWorldPosition()
		{
			var stick = CalculateAnalogInput();
			var pos = stick.NormalizedDirection;
			pos = (Vector2)_transform.position + pos * _gamepadAimDistanceWorld;
			
			return new AimInputReading(
				value: pos, 
				valueMissing: stick.NoStickInput, 
				valueFailedChecks: false,
				valueDisplayable: !stick.ResultIsZero);
		}

		private StickInput CalculateAnalogInput()
		{
			StickInput result = new StickInput();
			Vector2 stick = _gamePadDirectionRef.action.ReadValue<Vector2>();
			if (stick.sqrMagnitude > 0.0001f)
			{
				result.NormalizedDirection = stick.normalized;
			}
			else
			{
				result.NormalizedDirection = _lastDirection;
				result.NoStickInput = true;
			}
			_lastDirection = result.NormalizedDirection;

			return result;
		}
		
		private struct StickInput
		{
			public Vector2 NormalizedDirection;
			public bool NoStickInput;
			public bool ResultIsZero => NormalizedDirection.sqrMagnitude < 0.0001f;
		}
	}
}