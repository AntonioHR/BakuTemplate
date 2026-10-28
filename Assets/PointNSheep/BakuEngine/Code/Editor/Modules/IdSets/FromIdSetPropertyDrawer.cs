using System;
using System.Linq;
using PointNSheep.BakuEngine.IdSets;
using UnityEditor;
using UnityEngine;

namespace PointNSheep.BakuEngine.Common.Editor
{
    [CustomPropertyDrawer(typeof(FromIdSetAttribute))]
    public class FromIdSetPropertyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            var att = fieldInfo.GetCustomAttributes(typeof(FromIdSetAttribute), false).FirstOrDefault() as FromIdSetAttribute;
            Debug.Assert(att != null);
            if (property.propertyType != SerializedPropertyType.String)
            {
                EditorGUI.LabelField(position, label.text, "Use Animation ID Attribute with string.");
                return;
            }
            string[] clips = null;

            if (att.setId == null)
                clips = FindListSource<IIdSetSource>(property)?.GetIds();
            else
                clips = FindListSource<IMultiIdSetSource>(property)?.GetIds(att.setId);

            if (clips == null)
            {
                EditorGUI.LabelField(position, label.text, "Use Animation ID Attribute in objects with a parent of type IIDSetSource");
                return;
            }
            
            if (clips.Length > 0)
            {
                int prevIndex = Array.IndexOf(clips, property.stringValue);
                int index = EditorGUI.Popup(position, property.displayName, prevIndex, clips);
                if(index != prevIndex && index >= 0 && index< clips.Length)
                    property.stringValue = clips[index];
            }
            else
            {
                EditorGUI.PropertyField(position, property, label);
            }
        }
        
        private static T FindListSource<T>(SerializedProperty property) where T : class {
            var obj = property.serializedObject.targetObject;

            if(obj is XNode.Node && !(obj is T))
            {
                var node = obj as XNode.Node;
                obj = node.graph;
            }
            return obj as T;
        }
    }
}
