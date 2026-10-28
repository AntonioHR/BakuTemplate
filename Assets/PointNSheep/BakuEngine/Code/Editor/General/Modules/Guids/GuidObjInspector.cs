using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Guids;
using PointNSheep.BakuEngine.Utils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PointNSheep.BakuEngine.Editor.Guids
{
    [CustomEditor(typeof(GuidObject))]
    public class GuidObjInspector : UnityEditor.Editor
    {
        private const string OBJ_KEY_MSG = "Object Guid will be set on instance when instantiated";
        static Dictionary<string, GuidObject> storedSceneObjects;
        static Scene currentStoreObjectsScene;
        SerializedProperty objIDProp;
        bool guiEnabled;
        GuidObject guidObject;
     
        private void OnEnable()
        {
            guidObject = target as GuidObject;
            objIDProp = serializedObject.FindProperty("objID");
     
            if (storedSceneObjects == null || currentStoreObjectsScene != EditorSceneManager.GetActiveScene())
            {
                storedSceneObjects = new Dictionary<string, GuidObject>();
                currentStoreObjectsScene = EditorSceneManager.GetActiveScene();
            }
     
            AddThisObjectToCollection();
        }
     
        public override void OnInspectorGUI()
        {
            serializedObject.UpdateIfRequiredOrScript();
            DoGuidField();
            serializedObject.ApplyModifiedProperties();
        }
     
        private void DoGuidField()
        {
            GUI.enabled = false;
            EditorGUILayout.PropertyField(objIDProp);
            GUI.enabled = guiEnabled;
     
            if (!IsPrefabAsset())
            {
                if (string.IsNullOrEmpty(objIDProp.stringValue) || objIDProp.stringValue == OBJ_KEY_MSG) objIDProp.stringValue = System.Guid.NewGuid().ToString();
            }
            else if (IsPrefabAsset())
            {
                objIDProp.stringValue = "";
                EditorGUILayout.HelpBox(OBJ_KEY_MSG, MessageType.Warning);
            }
        }
     
        /// <summary>
        /// Returns false if the selected object isn't part of a prefab or is an instance of a prefab in a scene.
        /// </summary>
        /// <returns></returns>
        private bool IsPrefabAsset()
        {
            var prefabStage = UnityEditor.SceneManagement.PrefabStageUtility.GetPrefabStage(guidObject.gameObject);
            return !(!PrefabUtility.IsPartOfPrefabAsset(guidObject.gameObject) && prefabStage == null);
        }
     
        private void AddThisObjectToCollection()
        {
            if (!IsPrefabAsset())
            {
                if (!storedSceneObjects.ContainsKey(objIDProp.stringValue))
                {
                    storedSceneObjects.Add(objIDProp.stringValue, guidObject);
                }
                else
                {
                    if (storedSceneObjects[objIDProp.stringValue] != guidObject)
                    {
                        Debug.Log("Found same Guid on different scene objects, fixing...");
                        objIDProp.stringValue = System.Guid.NewGuid().ToString();
                        serializedObject.ApplyModifiedPropertiesWithoutUndo();
                        storedSceneObjects.Add(guidObject.objID, guidObject);
                    }
                }
            }
        }
        
        [MenuItem("Jammer Tools/Generate new Guids")]
        public static void GenerateNewGuids()
        {
            var objs = FindObjectsOfType<GuidObject>(includeInactive:true);
            foreach (var obj in objs)
            {
                SerializedObject serialized = new SerializedObject(obj);
                SerializedProperty idProp = serialized.FindProperty("objID");
                var prev = obj.objID;
                idProp.stringValue = System.Guid.NewGuid().ToString();
                serialized.ApplyModifiedPropertiesWithoutUndo();

                if(storedSceneObjects.ContainsKey(prev) && storedSceneObjects[prev] == obj)
                    storedSceneObjects.Remove(prev);

                storedSceneObjects[obj.objID] =  obj;
                EditorUtility.SetDirty(obj);
            }
            Debug.LogFormat("Generated Guids for {0} objects", objs.Length);
        }
        
        [MenuItem("Jammer Tools/Check GUIDs")]
        public static void CheckGUIDs()
        {
            var repeatTable = Resources.LoadAll<GUIDRepeatTable>("guid").First();
            var objs = FindObjectsOfType<GuidObject>(includeInactive:true);
            int generated = 0;
            foreach (var obj in objs)
            {
                SerializedObject serialized = new SerializedObject(obj);
                SerializedProperty idProp = serialized.FindProperty("objID");
                var prev = obj.objID;
                if (string.IsNullOrEmpty(prev))
                {
                    generated++;
                    Debug.Log($"New Guid for {obj}".WithColor(Color.yellow), obj.gameObject);
                    idProp.stringValue = System.Guid.NewGuid().ToString();
                    serialized.ApplyModifiedPropertiesWithoutUndo();

                    if (storedSceneObjects.ContainsKey(prev) && storedSceneObjects[prev] == obj)
                        storedSceneObjects.Remove(prev);

                    storedSceneObjects[obj.objID] = obj;
                    EditorUtility.SetDirty(obj);
                }
                
                repeatTable.AddFrom(obj);
            }
            Debug.LogFormat("Generated Guids for {0} objects", generated);
        }
    }
}