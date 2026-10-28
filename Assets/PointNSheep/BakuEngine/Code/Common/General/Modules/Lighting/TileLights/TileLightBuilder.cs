using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace PointNSheep.BakuEngine.Lighting
{
	public class TileLightBuilder : MonoBehaviour
	{
		public GenericDictionary<TileBase, string> tilesToPresets;
		public Tilemap source;
		public TileLight lightPrefab;
		public Transform lightsContainer;
		[ReadOnly]
		public List<TileLight> lights = new List<TileLight>();

		private void Awake()
		{
			source.GetComponentInParent<CompositeCollider2D>().gameObject.SetActive(false);
		}

		// [Button]
		// private void GetFromComposite()
		// {
		// 	RuntimeEditorUtils.SafeSaveUndo(this, "Get path from composite collider");
		// 	var paths = source.GeneratePaths();
		// 	var p2D = paths.First();
		// 	var transf = source.transform;
		// 	var lightTrasnf =  light2D.transform;
		// 	var p3D = p2D.Select(v=>lightTrasnf.InverseTransformPoint(transf.TransformPoint(v))).ToArray();
		// 	light2D.SetShapePath(p3D);
		// }
	}
}