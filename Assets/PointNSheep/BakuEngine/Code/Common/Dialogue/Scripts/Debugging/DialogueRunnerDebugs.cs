using System;
using PointNSheep.BakuEngine.Debugging;
using TriInspector;
using UnityEngine;
using Yarn.Unity;
using Debug = System.Diagnostics.Debug;

namespace PointNSheep.BakuEngine.Dialogue
{
	public class DialogueRunnerDebugs : MonoBehaviour
	{
		private DialogueRunner _dialogueRunner;

		private void Awake()
		{
			_dialogueRunner = GetComponent<DialogueRunner>();
			Debug.Assert(_dialogueRunner.onDialogueComplete != null, "_dialogueRunner.onDialogueComplete != null");
			_dialogueRunner.onDialogueComplete.AddListener(LogComplete);
		}

		private void LogComplete()
		{
			PnSDebugging.Log($"Dialogue Complete. Might be an issue if it is running now. Running: {_dialogueRunner.IsDialogueRunning}", category:"Debug", color:Color.darkGoldenRod);
		}

		[Button]
		private void CurrentDialogue()
		{
			PnSDebugging.Log($"Dialogue Running ({_dialogueRunner.IsDialogueRunning}) {_dialogueRunner.Dialogue?.CurrentNode}"
				, category:"Debug", color:Color.darkGoldenRod);
		}
		
		
		[Button]
		private void CurrentDialogueTask()
		{
			PnSDebugging.Log($"Running DialogueTask ({_dialogueRunner.DialogueTask.IsCompleted()})", category:"Debug", color:Color.darkGoldenRod);
		}
	}
}