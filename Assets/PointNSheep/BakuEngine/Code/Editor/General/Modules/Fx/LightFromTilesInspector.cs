using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Lighting;
using PointNSheep.BakuEngine.Utils;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

namespace PointNSheep.BakuEngine.Fx
{
	[CustomEditor(typeof(TileLightBuilder))]
	public class LightFromTilesInspector : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			TileLightBuilder tileLight = (TileLightBuilder)target;
			EditorGUILayout.Space();
			if (GUILayout.Button("Generate Lights"))
			{
				GenerateLights(tileLight);
			}

			if (GUILayout.Button("Clear Lights"))
			{
				SpawnOrTrimLights(tileLight, 0);
			}

			if (GUILayout.Button("Toggle Grids"))
			{
				var rend = tileLight.source.GetComponent<TilemapRenderer>();
				rend.enabled = !rend.enabled;
			}
		}

		private void GenerateLights(TileLightBuilder tileLightBuilder)
		{
			Undo.RecordObject(tileLightBuilder, "Generate Lights");
			var source = tileLightBuilder.source;
			
			var paths = source.GeneratePaths();
			
			SpawnOrTrimLights(tileLightBuilder, paths.Count);


			int index = 0;
			foreach (var p2D in paths)
			{
				var tileLight = tileLightBuilder.lights[index];
				Undo.RecordObject(tileLight, "Generate Lights");
				Undo.RecordObject(tileLight.transform, "Generate Lights");
				Undo.RecordObject(tileLight.light2D, "Generate Lights");
				
				var transf = source.transform;
				var lightTrasnf =  tileLight.transform;
				var avgPos = p2D.Aggregate(Vector2.zero, (current, pos) => current + pos) * (1f / p2D.Count);
				var worldPos = source.transform.TransformPoint(avgPos); 
				lightTrasnf.position = worldPos;
				var p3D = p2D.Select(v=>lightTrasnf.InverseTransformPoint(transf.TransformPoint(v))).ToArray();
				tileLight.light2D.SetShapePath(p3D);
				var tile = SampleTile(p2D, tileLightBuilder.source);
				if (tile != null && tileLightBuilder.tilesToPresets.TryGetValue(tile, out var id))
				{
					tileLight.activePreset = id;
					tileLight.Refresh();
				}
				
				PrefabUtility.RecordPrefabInstancePropertyModifications(lightTrasnf);
				PrefabUtility.RecordPrefabInstancePropertyModifications(tileLight.light2D);
				PrefabUtility.RecordPrefabInstancePropertyModifications(tileLight);

				EditorUtility.SetDirty(tileLight);
				EditorUtility.SetDirty(tileLight.light2D);
				
				index++;
			}
		}

		private TileBase SampleTile(List<Vector2> p2D, Tilemap tilemap)
		{
			var avgPos = p2D.Aggregate(Vector2.zero, (current, pos) => current + pos) * (1f / p2D.Count);
			var cellPos = tilemap.LocalToCell(avgPos);
			var tile = tilemap.GetTile(cellPos);
			PnSDebugging.Log($"Sampled Tile: {tile}");
			return tile;
		}

		private void SpawnOrTrimLights(TileLightBuilder tileLightBuilder, int pathsCount)
		{
			while (tileLightBuilder.lights.Count < pathsCount)
			{
				var instance = (GameObject)PrefabUtility.InstantiatePrefab(tileLightBuilder.lightPrefab.gameObject, tileLightBuilder.lightsContainer);
				tileLightBuilder.lights.Add(instance.GetComponent<TileLight>());
				Undo.RegisterCreatedObjectUndo(instance, "Generate Lights");
			}

			while (tileLightBuilder.lights.Count > pathsCount)
			{
				Undo.DestroyObjectImmediate(tileLightBuilder.lights[pathsCount].gameObject);
				tileLightBuilder.lights.RemoveAt(pathsCount);
			}
			EditorUtility.SetDirty(tileLightBuilder);
		}
	}
}