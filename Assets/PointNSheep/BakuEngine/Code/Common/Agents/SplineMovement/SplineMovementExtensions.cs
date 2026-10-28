using System.Linq;
using CleverCrow.Fluid.BTs.Trees;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Splines;

namespace PointNSheep.BakuEngine.Agents
{
	public static class SplineMovementExtensions
	{
		public static BehaviorTreeBuilder MoveToNextNode(this BehaviorTreeBuilder builder, SplineMovement movement)
		{
			return movement.MoveToNextNode(builder);
		}
		
		public static BehaviorTreeBuilder BuildSplineMovementTree(this SplineMovement movement)
		{
			return movement.SeekerGameObject
				.StartTree()
				.MoveToNextNode(movement);
		}

		public static BehaviorTreeBuilder BuildSplineMovementTree(this FlockingSeeker2D seeker,
			SplineMovementPreset preset)
		{
			return BuildSplineMovementTree(preset.Build(seeker));
		}

		public static void DrawGizmos(this SplineMovementPreset preset, Spline spline = null)
		{
			spline??= preset.GetSpline();
		
			if (spline == null)
				return;
			if(spline.Count < 2)
				return;
			Gizmos.color = ColorUtils.PastelRed;

			var prevPos = preset.splineContainer.CalculateKnotPos(spline.First());
			foreach (var knot in spline.Knots.Skip(1))
			{
				var currPos = preset.splineContainer.CalculateKnotPos(knot);
				Draw(currPos, prevPos);
				prevPos = currPos;
			}

			if (preset.mode == SplinePathMode.Loop)
			{
				Draw(prevPos, preset.splineContainer.CalculateKnotPos(spline.First()));
			}

			void Draw(Vector2 currPos, Vector2 vector2)
			{
				Gizmos.DrawSphere(currPos, 0.1f);
				Gizmos.DrawLine(vector2, currPos);
			}
		}
		public static Vector2 CalculateKnotPos(this SplineContainer container, BezierKnot knot)
		{
			return container.transform.TransformPoint(knot.Position.ToVector3());
		}
		
	}
}