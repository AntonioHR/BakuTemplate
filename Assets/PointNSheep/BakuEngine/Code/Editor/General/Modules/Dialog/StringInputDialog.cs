using System;
using UnityEditor;
using UnityEngine;

namespace PointNSheep.BakuEngine.Editor.Dialog
{
	public class StringInputDialog : EditorWindow
	{
		string inputText = "";
		Action<string> onComplete;

		public static void ShowDialog(string title, Action<string> callback)
		{
			StringInputDialog window = CreateInstance<StringInputDialog>();
			window.titleContent = new GUIContent(title);
			window.onComplete = callback;
			window.ShowAuxWindow(); // Opens as a popup
		}

		void OnGUI()
		{
			inputText = EditorGUILayout.TextField("Enter Name:", inputText);
			if (GUILayout.Button("OK"))
			{
				onComplete?.Invoke(inputText);
				Close();
			}
		}
	}
}
