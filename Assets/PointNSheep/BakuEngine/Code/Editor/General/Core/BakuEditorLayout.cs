using UnityEditor;
using UnityEngine;

namespace PointNSheep.BakuEngine.Editor.Editor.Core
{
	public static class BakuEditorLayout
	{

		public static string DrawPathField(string label, string path, bool isSavePanel = false)
		{
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField(label, GUILayout.Width(80));
			path = EditorGUILayout.TextField(path);

			if (GUILayout.Button("Browse", GUILayout.Width(70)))
			{
				string selected = isSavePanel
					? EditorUtility.SaveFilePanel(label, "", "", "csv")
					: EditorUtility.OpenFilePanel(label, "", "csv");

				if (!string.IsNullOrEmpty(selected))
				{
					path = selected;
				}
			}

			EditorGUILayout.EndHorizontal();
			return path;
		}
	}
}