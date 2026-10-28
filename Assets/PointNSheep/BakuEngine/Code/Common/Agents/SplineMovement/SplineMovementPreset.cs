using System;
using System.Linq;
using PointNSheep.BakuEngine.CharacterControls;
using TriInspector;
using UnityEngine.Splines;

namespace PointNSheep.BakuEngine.Agents
{
	[Serializable]
	public class SplineMovementPreset
	{
		public SplinePathMode mode;
		public SplineContainer splineContainer;
		
		[Dropdown(nameof(_GetSplineIndices))]
		public int splineIndex;
		public float waitTimeRegular;
		public float waitTimeRegularExtremities;
		
		public SplineMovement Build(FlockingSeeker2D seeker)
		{
			return new SplineMovement(seeker, BuildParameters());
		}
		private SplineMovementParameters BuildParameters()
		{
			return new SplineMovementParameters(mode, splineContainer, GetSpline(), waitTimeRegular, waitTimeRegularExtremities);
		}
		private int[] _GetSplineIndices()
		{
			return Enumerable.Range(0, splineContainer.Splines.Count).ToArray();
		}
		public Spline GetSpline()
		{
			if (splineContainer == null || splineContainer.Splines.Count == 0)
				return null;
			return splineContainer.Splines[splineIndex];
		}
	}
}