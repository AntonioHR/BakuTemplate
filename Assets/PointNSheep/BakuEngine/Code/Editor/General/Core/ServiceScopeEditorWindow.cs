using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Utils;
using UnityEditor;
using UnityEngine;

namespace PointNSheep.BakuEngine.Editor.Editor.Core
{

    public class ServiceScopeInspectorWindow : EditorWindow
    {
        private Vector2 _scroll;

        [MenuItem("BakuEngine/Code/ServicesBinding")]
        public static void Open()
        {
            var assemblyConfig = BakuConfigs.FindByResource<BakuEngineAssemblyConfigs>();
            GetWindow<ServiceScopeInspectorWindow>("Service Bindings");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("BakuEngine Service Bindings", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            var assemblies = ReflectionUtils.GetServiceAssemblies();

            var serviceTypes = assemblies.GetConcreteSubtypesOf<BakuService>();
            var scopeAttributes = assemblies.GetConcreteSubtypesOf<ScopedServiceAttribute>();

            DrawScopedServices(scopeAttributes, serviceTypes);
            DrawUnscopedServices(scopeAttributes, serviceTypes);

            EditorGUILayout.EndScrollView();
        }

        private void DrawScopedServices(
            List<Type> scopeAttributes,
            List<Type> serviceTypes)
        {
            foreach (var scopeAttr in scopeAttributes)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField(scopeAttr.Name, EditorStyles.boldLabel);

                var scopedServices = serviceTypes
                    .Where(s => s.GetCustomAttribute(scopeAttr) != null)
                    .ToList();

                if (scopedServices.Count == 0)
                {
                    EditorGUILayout.LabelField("— No services bound to this scope —", EditorStyles.miniLabel);
                    continue;
                }

                foreach (var service in scopedServices)
                {
                    EditorGUILayout.LabelField($"• {service.Name}");
                }
            }
        }

        private void DrawUnscopedServices(
            List<Type> scopeAttributes,
            List<Type> serviceTypes)
        {
            EditorGUILayout.Space();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Unscoped Services", EditorStyles.boldLabel);

            var unscoped = serviceTypes
                .Where(s =>
                    !scopeAttributes.Any(attr => s.GetCustomAttribute(attr) != null))
                .ToList();

            if (unscoped.Count == 0)
            {
                EditorGUILayout.LabelField("— All services are scoped —", EditorStyles.miniLabel);
                return;
            }

            foreach (var service in unscoped)
            {
                EditorGUILayout.LabelField($"• {service.Name}", EditorStyles.label);
            }
        }
    }

}