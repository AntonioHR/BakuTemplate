using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PointNSheep.BakuEngine.Utils
{
	public static class Light2DUtils
	{
		public static void MatchToCollider(this Light2D light, Collider2D collider)
		{
			if (collider is PolygonCollider2D pol)
			{
				var points = pol.points.Select(p => MathExtensions.To3D(p, 0));
				light.SetShapePath(points.ToArray());
			} else if (collider is BoxCollider2D box)
			{
				var rect = new Rect(box.offset - box.size * 0.5f, box.size);
				light.SetShapePath(rect.ToShapePath());
			}
			else
			{
				var bounds = collider.bounds;
				var rect = new Rect(collider.transform.TransformPoint(bounds.min), bounds.size);
				light.SetShapePath(rect.ToShapePath());
			}
		}
		public static void SetBeamShapePath(Vector2 start, Vector2 end, float width, ref Vector3[] path)
		{
			Debug.Assert(path.Length == 4);
			Vector2 dir = (end - start).normalized;
			Vector2 perp = new Vector2(-dir.y, dir.x);
			path[0] = start - perp;
			path[1] = end - perp;
			path[2] = end + perp;
			path[3] = start + perp;
		}

		public static Vector3[] ToShapePath(this Bounds bounds)
		{
			return new Rect(bounds.center, bounds.size).ToShapePath();
		}
		public static Vector3[] ToShapePath(this Rect rect)
		{
			return new Vector3[]
			{
				rect.min,
				rect.min + new Vector2(rect.width, 0),
				rect.max,
				rect.max - new Vector2(rect.width, 0),
			};
		}
	}
}