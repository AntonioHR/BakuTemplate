using System;
using PointNSheep.BakuEngine.BakuVars;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using Yarn.Unity;
using Zenject;
using Object = UnityEngine.Object;

namespace PointNSheep.Common.Dialogue
{
	public class CutsceneRunner: ICutsceneRunner
	{
		public event Action CutsceneStarted;
		public event Action CutsceneFinished;
		
		private readonly DialogueRunner _dialogueRunner;
		private readonly ICharacterAllocationHandler _characterAllocationHandler;
		private readonly DialogueRunnerInitializer _runnerInitializer;

		public bool IsBusy => _dialogueRunner.IsDialogueRunning;

		public CutsceneRunner(DialogueRunner dialogueRunner, DialogueRunnerInitializer runnerInitializer, ICharacterAllocationHandler characterAllocationHandler)
		{
			_dialogueRunner = dialogueRunner;
			_runnerInitializer = runnerInitializer;
			_characterAllocationHandler = characterAllocationHandler;
		}

		#region Initialization
		[Inject]
		private void Init()
		{
			_runnerInitializer.ConfigureRunner(_dialogueRunner);
		}
		#endregion
		#region Public Methods
		public async Awaitable StartNodeAsCutscene(string node)
		{
			try
			{
				PnSDebugging.Assert(!_dialogueRunner.IsDialogueRunning,
					$"Tried to run Dialogue Node {node}, but  Node {_dialogueRunner.Dialogue?.CurrentNode} is already running");
				_characterAllocationHandler.ClearBusyChars(_dialogueRunner);
				PnSDebugging.Log($"Starting Dialogue Node {node}");
				var task = _dialogueRunner.StartDialogue(node);
				OnDialogueStarted();
				await task;
				await _dialogueRunner.DialogueTask;
				OnDialogueComplete();
			}
			catch (Exception e)
			{
				PnSDebugging.LogError($"{e.Message}\n{e.StackTrace}", category: "Dialogue");
				throw;
			}
		}
		private void OnDialogueStarted()
		{
			Debug.Log("Cutscene Started");
			CutsceneStarted?.Invoke();
		}
		private void OnDialogueComplete()
		{
			Debug.Log("Cutscene Completed");
			CutsceneFinished?.Invoke();
		}
		#endregion
	}
}