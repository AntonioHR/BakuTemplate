using System;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public class MouseAimCalculator : AimCalculator
	{
		[Serializable]
		public class Parameters
		{
			//CalculatedByScreenHeight
			public float deadZoneSizeScreenSpace = .1f;
			public float deadZoneIgnoreBorderRange = .1f;
			public float deadZoneIgnoreFacingBorderAngleRange = 60;
		}
		private readonly Parameters _parameters;
		private readonly InputActionReference _cursorRef;
		private readonly Camera _mainCam;
		private readonly Transform _transform;

		public MouseAimCalculator(InputActionReference cursorRef, Camera mainCam, Transform transform, Parameters parameters)
		{
			_cursorRef = cursorRef;
			_mainCam = mainCam;
			_transform = transform;
			_parameters = parameters;
		}


		public override AimInputReading ReadAimDirectionVector()
		{
			Calculate(out AimResult result);
			return new AimInputReading(
				result.DirectionLengthVector,
				valueMissing: false, 
				valueFailedChecks: result.IsInDeadZone,
				valueDisplayable: true);
		}

		public override AimInputReading ReadAimPointerWorldPosition()
		{
			Calculate(out AimResult result);
			return new AimInputReading(
				result.WorldPoint,
				valueMissing: false, 
				valueFailedChecks: result.IsInDeadZone,
				valueDisplayable: true);
		}

		private void Calculate(out AimResult result)
		{
			result = new AimResult();
			result.ScreenPoint = GetScreenPos();
			result.WorldPoint = _mainCam.ScreenToWorldPoint(result.ScreenPoint);
			result.DirectionLengthVector = result.WorldPoint - (Vector2)_transform.position;
			CalculateDeadZone(ref result);
		}

		private void CalculateDeadZone(ref AimResult result)
		{
			//orthographicSize is half the height of the camera volume
			float sizeWorld = _mainCam.orthographicSize * 2;
			result.IsInDeadZone = result.DirectionLengthVector.magnitude <= sizeWorld * _parameters.deadZoneSizeScreenSpace;

			if (result.IsInDeadZone)
			{
				//Vectors
				var viewportPos = (Vector2)_mainCam.WorldToViewportPoint(_transform.position);
				var toBorder =
					MathExtensions.RectBorderDistance(viewportPos, Rect.MinMaxRect(0, 0, 1, 1));
				var fromCenter = viewportPos - (Vector2.one * .5f);
				
				//Calculations
				var distance = Mathf.Min(toBorder.x, toBorder.y);
				var angle = Vector2.Angle(fromCenter, result.DirectionLengthVector);
				
				//Results
				bool nearBorder = distance < _parameters.deadZoneIgnoreBorderRange;
				bool facingBorder = angle < _parameters.deadZoneIgnoreFacingBorderAngleRange;

				PnSDebugging.Log($"Angle: {angle}, Distance: {distance}", category: "Debug",
					color: nearBorder && facingBorder ? Color.green : Color.yellow);
				
				Debug.DrawRay(_transform.position, fromCenter * 10,Color.cadetBlue);
				Debug.DrawRay(_transform.position, result.DirectionLengthVector * 10,
					nearBorder && facingBorder ? Color.green : Color.yellow);
				if (nearBorder && facingBorder)
				{
					result.IsInDeadZone = false;
				}
			}

		}

		private Vector2 GetScreenPos()
		{
			return _cursorRef.action.ReadValue<Vector2>();
		}

		public struct AimResult
		{
			public Vector2 ScreenPoint;
			public Vector2 WorldPoint;
			public Vector2 DirectionLengthVector;
			public bool IsInDeadZone;
		}
	}
}