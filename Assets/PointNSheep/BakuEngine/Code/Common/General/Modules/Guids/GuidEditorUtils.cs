#if UNITY_EDITOR
using UnityEditor;
#endif

using UnityEngine;

namespace PointNSheep.BakuEngine.Guids
{
	public static class GuidEditorUtils
	{
		public static void RefreshInEditor<TDatabase, TAsset>(this TDatabase target) 
			where TDatabase : GUIDAssetDatabase<TAsset>
			where TAsset : ScriptableObjectWithGuid
		{
#if UNITY_EDITOR
			Undo.RecordObject(target, "Refresh");
			target.allItems.Clear();

			string query = $"t:{typeof(TAsset).Name}";
			Debug.Log($"Updating with query{query}");
			foreach (var guid in AssetDatabase.FindAssets(query))
			{
				string assetPath = AssetDatabase.GUIDToAssetPath(guid);
				TAsset asset = AssetDatabase.LoadAssetAtPath<TAsset>(assetPath);
				target.allItems.Add(guid, asset);
			}

			EditorUtility.SetDirty(target);
			AssetDatabase.Refresh();
#endif
		}
	}
}