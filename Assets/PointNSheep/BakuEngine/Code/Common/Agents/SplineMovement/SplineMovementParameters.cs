using UnityEngine.Splines;

namespace PointNSheep.BakuEngine.Agents
{
	public class SplineMovementParameters
	{
		public SplineMovementParameters(SplinePathMode mode, SplineContainer splineContainer, Spline spline, float waitTimeRegular, float waitTimeRegularExtremities)
		{
			Mode = mode;
			SplineContainer = splineContainer;
			Spline = spline;
			WaitTimeRegular = waitTimeRegular;
			WaitTimeRegularExtremities = waitTimeRegularExtremities;
		}

		public readonly SplinePathMode Mode;
		public readonly SplineContainer SplineContainer;
		public readonly Spline Spline;
		public readonly float WaitTimeRegular;
		public readonly float WaitTimeRegularExtremities;
	}
}