using System.Linq;
using Oddworm.Framework;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

namespace PointNSheep.BakuEngine.CameraModule
{
	public class SplineLerper : PositionLerper
	{
		[SerializeField] private SplineContainer splineContainer;
		[Dropdown(nameof(_GetSplineIndices))]
		[SerializeField] private int splineIndex;

		[SerializeField] private bool useSplineProjection = false;
		public override float GetLerp(Vector3 position)
		{
			var spline = GetSpline();
			var toLocal = splineContainer.transform.InverseTransformPoint(position);
			if (useSplineProjection)
			{
				SplineUtility.GetNearestPoint(spline, toLocal.ToFloat3(), out float3 result, out float t);
				DbgDraw.Sphere(result.ToVector3(), Quaternion.identity, Vector3.one * .25f, Color.red);

				return t;
			}
			else
			{
				return MathExtensions.GetInverseLerpProjection(spline[0].Position.ToVector3(), spline.Last().Position.ToVector3(), toLocal);
			}
		}
		
		private Spline GetSpline()
		{
			if (splineContainer == null || splineContainer.Splines.Count == 0)
				return null;
			return splineContainer.Splines[splineIndex];
		}
		
		#region Inspector Utilities
		private int[] _GetSplineIndices()
		{
			return Enumerable.Range(0, splineContainer.Splines.Count).ToArray();
		}
		#endregion
	}
}