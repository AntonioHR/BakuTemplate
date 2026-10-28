using System;
using PointNSheep.BakuEngine.BakuVars;
using Zenject;

namespace PointNSheep.Common.Dialogue
{
	public class CutsceneStateVarTracking : IDisposable
	{
		private readonly CutsceneRunner _cutsceneRunner;
		private readonly FlagVariable _isRunningChatVariable;

		public CutsceneStateVarTracking(CutsceneRunner cutsceneRunner, FlagVariable isRunningChatVariable)
		{
			_cutsceneRunner = cutsceneRunner;
			_isRunningChatVariable = isRunningChatVariable;
		}

		[Inject]
		private void Init()
		{
			_cutsceneRunner.CutsceneStarted += OnCutsceneStarted;
			_cutsceneRunner.CutsceneFinished += OnCutsceneFinished;
			
		}

		public void Dispose()
		{
			_cutsceneRunner.CutsceneStarted -= OnCutsceneStarted;
			_cutsceneRunner.CutsceneFinished -= OnCutsceneFinished;
		}

		private void OnCutsceneFinished()
		{
			_isRunningChatVariable.Lower();
		}
		private void OnCutsceneStarted()
		{
			_isRunningChatVariable.Raise();
		}

	}
}