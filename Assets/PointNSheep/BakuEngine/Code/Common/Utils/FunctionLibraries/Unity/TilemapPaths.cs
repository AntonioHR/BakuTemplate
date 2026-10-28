using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace PointNSheep.BakuEngine.Utils
{
	public static class TilemapPaths
	{	
		public static List<List<Vector2>> GeneratePaths(this Tilemap tilemap)
		{
			var result = new List<List<Vector2>>();
			GeneratePaths(tilemap, result);
			return result;
		}


		public static void GeneratePaths(Tilemap tilemap, List<List<Vector2>> result)
		{
			result.Clear();
			
			var go = tilemap.gameObject;
 
			var rb = go.GetComponent<Rigidbody2D>();
			var tc = go.GetComponent<TilemapCollider2D>();
			var cc = go.GetComponent<CompositeCollider2D>();
 
			bool addedRb = rb == null;
			bool addedTc = tc == null;
			bool addedCc = cc == null;
 
			if (addedRb) rb = go.AddComponent<Rigidbody2D>();
			if (addedTc) tc = go.AddComponent<TilemapCollider2D>();
			if (addedCc) cc = go.AddComponent<CompositeCollider2D>();
 
			var prevBodyType = rb.bodyType;
			var prevCompositeOp = tc.compositeOperation;
			var prevGeometryType = cc.geometryType;


			try
			{
				rb.bodyType = RigidbodyType2D.Static;
				tc.compositeOperation = Collider2D.CompositeOperation.Merge;
				cc.geometryType = CompositeCollider2D.GeometryType.Polygons;
				
				cc.GenerateGeometry();
				
 
				var path = new List<Vector2>();
				for (int i = 0; i < cc.pathCount; i++)
				{
					path.Clear();
					cc.GetPath(i, path);
					result.Add(new List<Vector2>(path));
				}
			}
			finally
			{
				if (addedCc)
				{
					DestroyComponent(cc);
				}
				else
				{
					cc.geometryType = prevGeometryType;
				}
 
				if (addedTc)
				{
					DestroyComponent(tc);
				}
				else
				{
					tc.compositeOperation = prevCompositeOp;
				}
 
				if (addedRb)
				{
					DestroyComponent(rb);
				}
				else
				{
					rb.bodyType = prevBodyType;
				}
			}
			
		}
		
 
		private static void DestroyComponent(Object component)
		{
			if (component == null) return;
 
#if UNITY_EDITOR
			if (!Application.isPlaying)
			{
				Object.DestroyImmediate(component);
				return;
			}
#endif
			Object.Destroy(component);
		}
	}
}