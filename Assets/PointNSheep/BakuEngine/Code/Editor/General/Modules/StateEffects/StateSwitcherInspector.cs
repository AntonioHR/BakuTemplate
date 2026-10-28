using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using PointNSheep.BakuEngine.Utils;
using UnityEditor;
using UnityEngine;

namespace PointNSheep.BakuEngine.Editor.StateEffects
{
    [CustomEditor(typeof(StateSwitcher<>), true)]
    public class StateSwitcherInspector : UnityEditor.Editor
    {
        private SerializedProperty effectsProperty;
        private List<Type> availableStateEffectTypes;
        private string[] stateEffectTypeNames;
        private int selectedTypeIndex = 0;
        private Dictionary<int, bool> foldoutStates = new Dictionary<int, bool>();

        private void OnEnable()
        {
            // Add null checks for serializedObject
            if (serializedObject == null || serializedObject.targetObject == null)
                return;
                
            effectsProperty = serializedObject.FindProperty("effects");
            
            // Find all types that inherit from StateEffectBase
            FindAvailableStateEffectTypes();
        }

        private void FindAvailableStateEffectTypes()
        {
            availableStateEffectTypes = new List<Type>();
            
            try
            {
                // Get all assemblies and search for StateEffectBase implementations
                foreach (var assembly in System.AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        var types = assembly.GetTypes()
                            .Where(t => !t.IsAbstract && 
                                       typeof(StateEffectBase).IsAssignableFrom(t) &&
                                       t != typeof(StateEffectBase))
                            .ToList();
                        
                        availableStateEffectTypes.AddRange(types);
                    }
                    catch (ReflectionTypeLoadException)
                    {
                        // Skip assemblies that can't be loaded
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Error finding StateEffect types: {e.Message}");
            }
            
            stateEffectTypeNames = availableStateEffectTypes.Count > 0 
                ? availableStateEffectTypes.Select(t => t.Name).ToArray()
                : new string[] { "No StateEffect types found" };
        }

        public override void OnInspectorGUI()
        {
            // Add comprehensive null checks
            if (serializedObject == null || serializedObject.targetObject == null)
            {
                EditorGUILayout.HelpBox("SerializedObject is null", MessageType.Error);
                return;
            }

            if (effectsProperty == null)
            {
                EditorGUILayout.HelpBox("Effects property not found", MessageType.Error);
                return;
            }

            if (stateEffectTypeNames == null)
            {
                EditorGUILayout.HelpBox("StateEffect type names not initialized", MessageType.Error);
                return;
            }

            try
            {
                serializedObject.Update();
                
                // Effects section header
                EditorGUILayout.LabelField("State Effects", EditorStyles.largeLabel);
                EditorGUILayout.Space();
                
                // Add new effect dropdown
                EditorGUILayout.BeginVertical("helpBox");
                EditorGUILayout.BeginHorizontal();
                
                GUI.enabled = availableStateEffectTypes != null && availableStateEffectTypes.Count > 0;
                selectedTypeIndex = EditorGUILayout.Popup("Add Effect", selectedTypeIndex, stateEffectTypeNames);
                
                if (GUILayout.Button("Add", GUILayout.Width(50)) && availableStateEffectTypes != null && availableStateEffectTypes.Count > 0)
                {
                    AddNewEffect();
                }
                GUI.enabled = true;
                
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                
                // Add utility buttons for maintenance
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Repopulate All Effects"))
                {
                    RepopulateAllEffects();
                }
                EditorGUILayout.EndHorizontal();
                
                EditorGUILayout.Space();
                
                // Draw existing effects
                if (effectsProperty.arraySize > 0)
                {
                    for (int i = 0; i < effectsProperty.arraySize; i++)
                    {
                        DrawStateEffectProperty(i);
                        EditorGUILayout.Space();
                    }
                }
                else
                {
                    EditorGUILayout.HelpBox("No state effects added yet.", MessageType.Info);
                }
                
                serializedObject.ApplyModifiedProperties();
            }
            catch (Exception e)
            {
                EditorGUILayout.HelpBox($"Error in OnInspectorGUI: {e.Message}", MessageType.Error);
                Debug.LogError($"StateSwitcherInspector error: {e}");
            }
        }

        private void AddNewEffect()
        {
            try
            {
                if (availableStateEffectTypes == null || availableStateEffectTypes.Count == 0 || selectedTypeIndex >= availableStateEffectTypes.Count)
                    return;
                
                var selectedType = availableStateEffectTypes[selectedTypeIndex];
                var newEffect = Activator.CreateInstance(selectedType) as StateEffectBase;
                
                if (newEffect != null)
                {
                    // Only populate when creating a new effect
                    PopulateEffect(newEffect);
                    
                    // Add to the list using SerializedProperty
                    effectsProperty.arraySize++;
                    var newElementProperty = effectsProperty.GetArrayElementAtIndex(effectsProperty.arraySize - 1);
                    newElementProperty.managedReferenceValue = newEffect;
                    
                    // Mark the object as dirty so Unity saves the changes
                    EditorUtility.SetDirty(target);
                    
                    // Set the new effect to be expanded by default
                    foldoutStates[effectsProperty.arraySize - 1] = true;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error adding new effect: {e}");
            }
        }

        private void RepopulateAllEffects()
        {
            try
            {
                bool anyChanges = false;
                
                for (int i = 0; i < effectsProperty.arraySize; i++)
                {
                    var effectProperty = effectsProperty.GetArrayElementAtIndex(i);
                    var effect = effectProperty.managedReferenceValue as StateEffectBase;
                    
                    if (effect != null)
                    {
                        if (PopulateEffect(effect))
                        {
                            anyChanges = true;
                        }
                    }
                }
                
                if (anyChanges)
                {
                    EditorUtility.SetDirty(target);
                    Debug.Log("Repopulated state effects due to enum changes.");
                }
                else
                {
                    Debug.Log("No changes needed - all effects are already properly sized.");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error repopulating effects: {e}");
            }
        }

        private bool PopulateEffect(StateEffectBase effect)
        {
            try
            {
                // Get the enum type from the StateSwitcher
                var stateSwitcherType = target?.GetType();
                if (stateSwitcherType != null)
                {
                    var enumType = GetEnumTypeFromStateSwitcher(stateSwitcherType);
                    
                    if (enumType != null)
                    {
                        // Check if populate is actually needed
                        if (IsPopulateNeeded(effect, enumType))
                        {
                            // Call Populate with the correct enum type
                            var populateMethod = effect.GetType().GetMethod("Populate");
                            if (populateMethod != null)
                            {
                                var genericPopulateMethod = populateMethod.MakeGenericMethod(enumType);
                                genericPopulateMethod.Invoke(effect, null);
                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error populating effect: {e}");
            }
            return false;
        }

        private bool IsPopulateNeeded(StateEffectBase effect, Type enumType)
        {
            try
            {
                // Get the stateData field using reflection
                var stateDataField = effect.GetType().GetField("stateData");
                if (stateDataField != null)
                {
                    var stateDataArray = stateDataField.GetValue(effect) as Array;
                    var enumValues = Enum.GetValues(enumType);
                    
                    // Check if the array is null or has wrong size
                    return stateDataArray == null || stateDataArray.Length != enumValues.Length;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error checking if populate is needed: {e}");
            }
            
            // Default to needing populate if we can't determine
            return true;
        }

        private Type GetEnumTypeFromStateSwitcher(Type stateSwitcherType)
        {
            try
            {
                // Walk up the inheritance hierarchy to find the generic StateSwitcher<T>
                var currentType = stateSwitcherType;
                while (currentType != null)
                {
                    if (currentType.IsGenericType && 
                        currentType.GetGenericTypeDefinition().Name.StartsWith("StateSwitcher"))
                    {
                        var genericArgs = currentType.GetGenericArguments();
                        if (genericArgs.Length > 0)
                            return genericArgs[0];
                    }
                    currentType = currentType.BaseType;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error getting enum type: {e}");
            }
            return null;
        }

        private void DrawStateEffectProperty(int index)
        {
            try
            {
                var effectProperty = effectsProperty.GetArrayElementAtIndex(index);
                
                if (effectProperty == null)
                {
                    DrawErrorBox(index, "Property is null");
                    return;
                }

                if (effectProperty.managedReferenceValue == null)
                {
                    DrawErrorBox(index, "null");
                    return;
                }

                var effect = effectProperty.managedReferenceValue as StateEffectBase;
                var effectTypeName = effect?.GetType().Name ?? "Unknown";
                
                // Ensure foldout state exists
                if (!foldoutStates.ContainsKey(index))
                {
                    foldoutStates[index] = true;
                }
                
                // Create a more prominent visual style
                var headerStyle = new GUIStyle("box");
                headerStyle.normal.background = MakeTexture(1, 1, new Color(0.3f, 0.3f, 0.3f, 0.5f));
                
                EditorGUILayout.BeginVertical(headerStyle);
                
                // Foldout header with effect name and remove button
                EditorGUILayout.BeginHorizontal();
                
                foldoutStates[index] = EditorGUILayout.Foldout(foldoutStates[index], "", true);
                
                var titleStyle = new GUIStyle(EditorStyles.boldLabel);
                titleStyle.fontSize = 13;
                EditorGUILayout.LabelField(effectTypeName, titleStyle);
                
                GUILayout.FlexibleSpace();
                
                if (GUILayout.Button("×", GUILayout.Width(20), GUILayout.Height(20)))
                {
                    effectsProperty.DeleteArrayElementAtIndex(index);
                    if (foldoutStates.ContainsKey(index))
                        foldoutStates.Remove(index);
                    EditorUtility.SetDirty(target); // Mark dirty when removing
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                    return;
                }
                EditorGUILayout.EndHorizontal();
                
                // Draw content if expanded
                if (foldoutStates[index])
                {
                    EditorGUILayout.BeginVertical("helpBox");
                    EditorGUI.indentLevel++;
                    
                    // Get all child properties
                    var iterator = effectProperty.Copy();
                    var endProperty = iterator.GetEndProperty();
                    
                    SerializedProperty stateDataProperty = null;
                    List<SerializedProperty> otherProperties = new List<SerializedProperty>();
                    
                    if (iterator.NextVisible(true))
                    {
                        do
                        {
                            if (SerializedProperty.EqualContents(iterator, endProperty))
                                break;
                            
                            if (iterator.name == "stateData")
                            {
                                stateDataProperty = iterator.Copy();
                            }
                            else
                            {
                                otherProperties.Add(iterator.Copy());
                            }
                        } 
                        while (iterator.NextVisible(false));
                    }
                    
                    // Draw other properties first (non-stateData properties)
                    if (otherProperties.Count > 0)
                    {
                        EditorGUILayout.LabelField("Properties", EditorStyles.boldLabel);
                        foreach (var prop in otherProperties)
                        {
                            EditorGUILayout.PropertyField(prop, true);
                        }
                        EditorGUILayout.Space();
                    }
                    
                    // Draw state data with custom labels in individual boxes
                    if (stateDataProperty != null && stateDataProperty.isArray)
                    {
                        var enumType = GetEnumTypeFromStateSwitcher(target.GetType());
                        if (enumType != null)
                        {
                            var enumValues = Enum.GetValues(enumType);
                            
                            EditorGUILayout.LabelField("State Data", EditorStyles.boldLabel);
                            
                            for (int i = 0; i < stateDataProperty.arraySize && i < enumValues.Length; i++)
                            {
                                var enumValue = enumValues.GetValue(i);
                                var enumName = enumValue.ToString();
                                
                                var elementProperty = stateDataProperty.GetArrayElementAtIndex(i);
                                
                                // Each state data in its own subtle box
                                EditorGUILayout.BeginVertical("box");
                                
                                var enumLabelStyle = new GUIStyle(EditorStyles.miniBoldLabel);
                                enumLabelStyle.normal.textColor = new Color(0.8f, 0.9f, 1f);
                                EditorGUILayout.LabelField(enumName, enumLabelStyle);
                                
                                EditorGUI.indentLevel++;
                                
                                // Draw all fields of the state data element
                                if (elementProperty != null)
                                {
                                    var elementIterator = elementProperty.Copy();
                                    var elementEnd = elementIterator.GetEndProperty();
                                    
                                    if (elementIterator.NextVisible(true))
                                    {
                                        do
                                        {
                                            if (SerializedProperty.EqualContents(elementIterator, elementEnd))
                                                break;
                                            
                                            EditorGUILayout.PropertyField(elementIterator, false);
                                        }
                                        while (elementIterator.NextVisible(false));
                                    }
                                }
                                
                                EditorGUI.indentLevel--;
                                EditorGUILayout.EndVertical();
                            }
                        }
                    }
                    
                    EditorGUI.indentLevel--;
                    EditorGUILayout.EndVertical();
                }
                
                EditorGUILayout.EndVertical();
            }
            catch (Exception e)
            {
                EditorGUILayout.HelpBox($"Error drawing effect {index}: {e.Message}", MessageType.Error);
                Debug.LogError($"Error drawing state effect {index}: {e}");
            }
        }

        private void DrawErrorBox(int index, string message)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField($"Effect {index}: {message}");
            if (GUILayout.Button("Remove"))
            {
                effectsProperty.DeleteArrayElementAtIndex(index);
                if (foldoutStates.ContainsKey(index))
                    foldoutStates.Remove(index);
                EditorUtility.SetDirty(target); // Mark dirty when removing
            }
            EditorGUILayout.EndVertical();
        }

        private Texture2D MakeTexture(int width, int height, Color color)
        {
            Color[] pix = new Color[width * height];
            for (int i = 0; i < pix.Length; i++)
                pix[i] = color;
            
            Texture2D result = new Texture2D(width, height);
            result.SetPixels(pix);
            result.Apply();
            return result;
        }
    }
}