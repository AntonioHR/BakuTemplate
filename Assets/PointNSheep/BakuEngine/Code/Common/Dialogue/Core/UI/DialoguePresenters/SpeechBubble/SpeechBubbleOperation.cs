using System.Threading;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using Yarn.Unity;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public abstract class SpeechBubbleOperation
	{
		private readonly CancellationTokenSource _cancellationSource;
		private bool _hasRun;
		public YarnTask ActiveTask { get; private set; }
		public SpeechBubble.State RunningState { get; }
		public SpeechBubble.State CompleteState { get; }

		protected SpeechBubbleOperation(CancellationToken token, SpeechBubble.State runningState, SpeechBubble.State completeState)
		{
			RunningState = runningState;
			CompleteState = completeState;
			_cancellationSource =
				CancellationTokenSource.CreateLinkedTokenSource(token, CancellationToken.None);
		}

		public async YarnTask Run()
		{
			Debug.Assert(!_hasRun, "SpeechBubbleOperation can only be run once.");
			_hasRun = true;
			PnSDebugging.Log($"Built Operation: {GetType().Name}", category:nameof(SpeechBubble), color:Color.deepPink);
			ActiveTask = BuildTask(_cancellationSource.Token);
			PnSDebugging.Log($"Started Operation: {GetType().Name}", category:nameof(SpeechBubble), color:Color.deepPink);
			await ActiveTask;
			PnSDebugging.Log($"Finished Operation: {GetType().Name}", category:nameof(SpeechBubble), color:Color.deepPink);
		}

		protected abstract YarnTask BuildTask(CancellationToken cancellationToken);

		public void Cancel()
		{
			_cancellationSource.Cancel();
		}
	}
}