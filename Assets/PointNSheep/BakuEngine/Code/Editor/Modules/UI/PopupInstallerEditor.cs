using PointNSheep.BakuEngine.UI;
using UnityEditor;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Editor.Editor.Modules.UI
{

	[CustomEditor(typeof(PopupInstaller<,>))]
	public class PopupInstallerEditor : UnityEditor.Editor
	{
		[MenuItem("CONTEXT/PopupInstaller/Add to GameObjectContext")]
		private static void AddToContext(MenuCommand command)
		{
			var installer = command.context as PopupInstaller;
			if (installer == null)
				return;

			var context = installer.GetComponent<GameObjectContext>();
			if (context == null)
			{
				Debug.LogWarning(
					"PopupInstaller requires a GameObjectContext on the same GameObject.",
					installer
				);
				return;
			}

			// Record undo BEFORE modifying serialized data
			Undo.RecordObject(context, "Add PopupInstaller to GameObjectContext");

			var contextSO = new SerializedObject(context);
			var installersProp = contextSO.FindProperty("_monoInstallers");

			if (installersProp == null || !installersProp.isArray)
			{
				Debug.LogError(
					"Could not find _monoInstallers on GameObjectContext. Zenject internals may have changed.",
					context
				);
				return;
			}

			// Avoid duplicates
			for (int i = 0; i < installersProp.arraySize; i++)
			{
				if (installersProp.GetArrayElementAtIndex(i).objectReferenceValue == installer)
				{
					Debug.Log("PopupInstaller already registered in GameObjectContext.", installer);
					return;
				}
			}

			installersProp.arraySize++;
			installersProp
				.GetArrayElementAtIndex(installersProp.arraySize - 1)
				.objectReferenceValue = installer;

			contextSO.ApplyModifiedProperties();

			EditorUtility.SetDirty(context);
		}
	}
}