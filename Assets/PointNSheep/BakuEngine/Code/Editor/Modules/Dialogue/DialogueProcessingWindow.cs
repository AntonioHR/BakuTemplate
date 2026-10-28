using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using PointNSheep.BakuEngine.Dialogue;
using PointNSheep.BakuEngine.Editor.Editor.Core;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace PointNSheep.BakuEngine.Editor.Modules.Dialogue
{
	public class DialogueProcessingWindow : EditorWindow
	{
		[SerializeField] private string filePath = "";
		[SerializeField] private DialogueExportPreset preset;

		private SerializedObject _serializedObject;

		[MenuItem("PointNSheep/Dialogue/Localization Processor")]
		private static void ShowWindow()
		{
			DialogueProcessingWindow window = GetWindow<DialogueProcessingWindow>();
			window.titleContent = new GUIContent("Dialogue Localization");
			window.minSize = new Vector2(420, 320);
			window.Show();
		}

		private void OnEnable()
		{
			_serializedObject = new SerializedObject(this);
			preset = Resources.LoadAll<DialogueExportPreset>("Dialogue").FirstOrDefault();
		}

		private void OnGUI()
		{
			_serializedObject.Update();

			EditorGUILayout.Space();
			EditorGUILayout.LabelField("Files", EditorStyles.boldLabel);
			filePath = BakuEditorLayout.DrawPathField("Read Path", filePath, isSavePanel: false);

			EditorGUILayout.Space();
			EditorGUILayout.PropertyField(_serializedObject.FindProperty("preset"), true);

			_serializedObject.ApplyModifiedProperties();

			EditorGUILayout.Space();
			bool canRun = !string.IsNullOrEmpty(filePath);

			using (new EditorGUILayout.HorizontalScope())
			{
				GUI.enabled = canRun;

				if (GUILayout.Button("Run Export", GUILayout.Height(30)))
				{
					RunProcessor(DialogueProcessMode.Export);
				}

				if (GUILayout.Button("Run Import", GUILayout.Height(30)))
				{
					RunProcessor(DialogueProcessMode.Import);
				}

				GUI.enabled = true;
			}

			if (!canRun)
			{
				EditorGUILayout.HelpBox("Set both a Read Path and a Write Path to run.", MessageType.Info);
			}
		}

		private void RunProcessor(DialogueProcessMode mode)
		{
			try
			{
				var dir = BakuEngineEditorUtils.DirectoryFromPath(filePath);
				var resultPath = EditorUtility.SaveFilePanel(mode.ToString(), dir, GetNewName(mode), "csv");
				
				var processor = new DialogueFileProcessor(preset.operations, filePath, resultPath, mode);
				processor.Run();
				EditorUtility.DisplayDialog("Dialogue Processor", $"{mode} completed successfully.", "OK");
				EditorUtility.RevealInFinder(resultPath);
				AssetDatabase.Refresh();
			}
			catch (Exception e)
			{
				Debug.LogException(e);
				EditorUtility.DisplayDialog("Dialogue Processor", $"{mode} failed:\n{e.Message}", "OK");
			}
		}

		private string GetNewName(DialogueProcessMode mode)
		{
			const string exportSuffix = "_export";
			const string importSuffix = "_import";
			var name = Path.GetFileNameWithoutExtension(filePath);
			switch (mode)
			{
				case DialogueProcessMode.Export:
					if(name.EndsWith(importSuffix))
						return name.Substring(0, name.Length - importSuffix.Length);
					return $"{name}{exportSuffix}";
				case DialogueProcessMode.Import:
					if(name.EndsWith(exportSuffix))
						return name.Substring(0, name.Length - exportSuffix.Length);
					return $"{name}{importSuffix}";
				default:
					throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
			}
		}
	}
}