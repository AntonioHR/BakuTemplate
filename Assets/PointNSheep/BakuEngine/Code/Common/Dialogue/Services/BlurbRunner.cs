using System;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.Common.Dialogue;
using UnityEngine;
using Yarn.Unity;
using Zenject;

namespace PointNSheep.BakuEngine.Dialogue.Installers
{
	//Each Blurb trigger is given its own runner
	public class BlurbRunner : IBlurbRunner
	{
		
		private readonly DialogueRunner _dialogueRunner;
		private readonly ICharacterAllocationHandler _characterAllocationHandler;
		private readonly DialogueRunnerInitializer _runnerInitializer;
		
		public bool IsBusy => _dialogueRunner.IsDialogueRunning;

		private object _activeDialogueToken;

		public BlurbRunner(DialogueRunner dialogueRunner, ICharacterAllocationHandler characterAllocationHandler, DialogueRunnerInitializer runnerInitializer)
		{
			_dialogueRunner = dialogueRunner;
			_characterAllocationHandler = characterAllocationHandler;
			_runnerInitializer = runnerInitializer;
		}

		#region Initialization
		[Inject]
		private void Init()
		{
			_runnerInitializer.ConfigureRunner(_dialogueRunner);
		}
		#endregion
		#region Public Methods
		public async Awaitable RunBlurb(string node, bool replaceIfBusy)
		{
			try
			{
				PnSDebugging.Assert(!_dialogueRunner.IsDialogueRunning || replaceIfBusy,
					$"Tried to run Dialogue Node {node}, but  Node {_dialogueRunner.Dialogue?.CurrentNode} is already running");
				var token = new object();
				_activeDialogueToken = token;
				if (_dialogueRunner.IsDialogueRunning && replaceIfBusy)
				{
					PnSDebugging.Log($"Stopping Blurb {_dialogueRunner.Dialogue?.CurrentNode} to run {node} because it is already running", category: "Dialogue - Blurb", color:Color.indianRed);
					await StopBlurb();
					await Awaitable.EndOfFrameAsync();
				}
				//Start Dialogue
				if (_activeDialogueToken != token)
				{
					PnSDebugging.Log($"Blurb {node} cancelled because it was stopped before it could run", category: "Dialogue - Blurb", color:Color.indianRed);
					return;
				}
				_characterAllocationHandler.ClearBusyChars(_dialogueRunner);
				PnSDebugging.Log($"Running Blurb Node {node}", category: "Dialogue - Blurb", color:Color.indianRed);
				await _dialogueRunner.StartDialogue(node);
				//Run Dialogue
				if(_activeDialogueToken != token) return;
				await _dialogueRunner.DialogueTask;
				await Awaitable.EndOfFrameAsync();
			}
			catch (Exception e)
			{
				PnSDebugging.LogError($"{e.Message}\n{e.StackTrace}", category: "Dialogue - Blurb");
				throw;
			}
		}

		private async Awaitable StopBlurb()
		{
			try
			{
				await _dialogueRunner.Stop().SuppressCancellationThrow();
			}
			catch (OperationCanceledException e)
			{
				PnSDebugging.Log($"Operation Cancel ignored from stopped dialogue. This is expected", category: "Dialogue - Blurb", color:Color.indianRed);
			}
		}

		#endregion

	}
}