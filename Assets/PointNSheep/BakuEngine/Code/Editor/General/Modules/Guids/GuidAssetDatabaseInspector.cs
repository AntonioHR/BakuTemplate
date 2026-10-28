using PointNSheep.BakuEngine.Guids;
using UnityEditor;
using UnityEngine;

namespace PointNSheep.BakuEngine.Editor.Guids
{
    /// <summary>
    /// For Usage, subclass this like this
    /// 
    /// [CustomEditor(typeof(EmailDatabase))]
    /// public class EmailDatabaseInspector:GuidAssetDatabaseInspector<EmailDatabase, EmailAsset>
    /// {
    /// }
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TAsset"></typeparam>
    public abstract class GuidAssetDatabaseInspector<T, TAsset>: UnityEditor.Editor where T: GUIDAssetDatabase<TAsset> where TAsset : ScriptableObject
    {

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var refs = target as T;

            if(GUILayout.Button("Refresh"))
            {
                Undo.RecordObject(target, "Refresh");
                refs.allItems.Clear();

                string query = $"t:{typeof(TAsset).Name}";
                Debug.Log($"Updating with query{query}");
                foreach (var guid in AssetDatabase.FindAssets(query))
                {
                    string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                    TAsset asset = AssetDatabase.LoadAssetAtPath<TAsset>(assetPath);
                    refs.allItems.Add(guid, asset);
                }

                EditorUtility.SetDirty(refs);
                AssetDatabase.Refresh();
            }


        }
    }
}
