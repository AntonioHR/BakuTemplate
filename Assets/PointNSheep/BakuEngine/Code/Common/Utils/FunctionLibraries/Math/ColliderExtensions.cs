using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public static class ColliderExtensions
	{
		public static Vector3 TransformLocalToWorld(this Collider2D col, Vector2 localPos)
		{
			var origin = col.bounds.center;

			var pos = (Vector2)origin + (localPos * col.bounds.extents);

			return col.ClosestPoint(pos);
		}
	}
}