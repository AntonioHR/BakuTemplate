using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
	public abstract class AimCalculator
	{
		public virtual void OnActivated(Vector2 aimDirection) { }

		public virtual void OnDeactivated() { }

		public virtual void Tick() { }
		public abstract AimInputReading ReadAimDirectionVector();
		public abstract AimInputReading ReadAimPointerWorldPosition();
	}

	public struct AimInputReading
	{
		public readonly Vector2 Value;
		public readonly bool ValueMissing;
		public readonly bool ValueFailedChecks;
		public readonly bool ValueDisplayable;

		public AimInputReading(Vector2 value, bool valueMissing, bool valueFailedChecks, bool valueDisplayable)
		{
			Value = value;
			ValueMissing = valueMissing;
			ValueFailedChecks = valueFailedChecks;
			ValueDisplayable = valueDisplayable;
		}


		public static implicit operator Vector2(AimInputReading v)
		{
			return v.Value;
		}
		public static implicit operator Vector2?(AimInputReading v)
		{
			return v.ValueMissing? null: v.Value;
		}
	}
}