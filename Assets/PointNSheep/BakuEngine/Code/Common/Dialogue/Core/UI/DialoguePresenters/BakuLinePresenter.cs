using System;
using System.Linq;
using System.Threading;
using Febucci.UI.Core;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.Utils;
using PointNSheep.Common.Dialogue;
using TriInspector;
using UnityEngine;
using Yarn.Unity;
using Zenject;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public class BakuLinePresenter : DialoguePresenterBase
	{
		[SerializeField] private SpeechBubble speechBubble;
		[SerializeField] private TypewriterCore typeWriter;
		[SerializeField] private bool autoAdvance = false;
		[SerializeField] private LineAdvancer lineAdvancer;
		[ShowIf(nameof(autoAdvance))][SerializeField] private float autoAdvanceDelay = 1f;
		[Inject]
		private IDialogueCharacterProvider _characterProvider;

		private Observable<DialogueCharacter> _activeCharacter;
		private CancellationTokenSource _dialogueOverTokenSource;
		public DialogueCharacter ActiveCharacter => _activeCharacter.Value;
		private const string TagAuto = "auto";
		
		public override async YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
		{
			var cancelTokenSource = _dialogueOverTokenSource;
			PnSDebugging.Assert(!cancelTokenSource.Token.IsCancellationRequested, $"Token {_dialogueOverTokenSource.Token} is already canceled", category:"Dialogue");
			PnSDebugging.Log($"Started Line: {line.GetHashCode()}, token {token.GetHashCode()} from {_dialogueOverTokenSource.Token.GetHashCode()}", category: "Dialogue", color:Color.cyan);
			try
			{
				await PrepareDialogueBoxForLineAsync(line, token.NextContentToken);
				//Safeguard for dialogue cancellation
				if(token.NextContentToken.IsCancellationRequested) return;
				ActiveCharacter?.OnTalkingStart();
				await typeWriter.ShowTextAsync(token.HurryUpToken, cancelTokenSource.Token).SuppressCancellationThrow();
				CheckCancellation();

				ActiveCharacter?.OnTalkingFinished();
				lineAdvancer?.OnLineDisplayComplete();

				await AwaitLineAdvance(line, token);
				CheckCancellation();
				await typeWriter.DisappearTextAsync(token.NextContentToken);
			}
			catch (OperationCanceledException e)
			{
				PnSDebugging.Log($"Cancelled line: {line.GetHashCode()}, token {token.GetHashCode()}", category:"Dialogue", color:Color.cyan);
				return;
			}
			PnSDebugging.Log($"Completed Line: {line.GetHashCode()}", category:"Dialogue", color:Color.cyan);

			void CheckCancellation()
			{	
				if (cancelTokenSource.Token.IsCancellationRequested || destroyCancellationToken.IsCancellationRequested || this == null)
				{
					throw new OperationCanceledException("Dialogue cancelled");
				}
			}
		}
		private async YarnTask AwaitLineAdvance(LocalizedLine line, LineCancellationToken token)
		{
			if(token.NextContentToken.IsCancellationRequested) return;
			
			if (line.Metadata.Any(s=>s.StartsWith(TagAuto)))
			{
				var auto = line.Metadata.First(s => s.StartsWith(TagAuto));
				if(float.TryParse(auto.Substring(TagAuto.Length), out var quickTime))
				{
					await YarnTask.Delay((int)(quickTime * 1000), token.NextContentToken).SuppressCancellationThrow();
				} else
				{
					//Do nothing, just 
				}
			} else if (autoAdvance)
			{
				await YarnTask.Delay((int)(autoAdvanceDelay * 1000), token.NextContentToken).SuppressCancellationThrow();
			}
			else
			{
				await YarnTask.WaitUntilCanceled(token.NextContentToken).SuppressCancellationThrow();
			}
		}


		private async YarnTask PrepareDialogueBoxForLineAsync(LocalizedLine line, CancellationToken cancellationToken)
		{
			if(cancellationToken.IsCancellationRequested) return;
			
			var charId = line.CharacterName;

			_characterProvider.TryGetCharacter(charId, out var character);
			
			character ??= _activeCharacter.Value;
			if (character == null)
			{
				Debug.LogError($"No Character Registered with Id {charId}. Using a fallback character");
				character = _characterProvider.GetFallbackCharacter();
			}
			
			bool textShown = false;

			await speechBubble.AwaitOperations();
			
			
			if ((character != null && _activeCharacter.SetValue(character)) || speechBubble.IsClosed)
			{
				await speechBubble.SwitchToCharacter(character, cancellationToken, ShowText);
			}
			else //Only triggers if bubble is already open and in current character
			{
				await speechBubble.ResizeToMatchText(ShowText, cancellationToken);
			}
			
			if(cancellationToken.IsCancellationRequested) return;
			
			if(!textShown)
				ShowText();

			void ShowText()
			{
				textShown = true;
				PnSDebugging.Log($"Triggered Show Text for line {line.TextWithoutCharacterName.Text}");
				typeWriter.ShowText(line.TextWithoutCharacterName.Text);
			}
		}

		public override async YarnTask OnDialogueStartedAsync()
		{
			PnSDebugging.Log($"Dialogue Start Triggered", category:"Dialogue", color:Color.yellow);
			if (typeWriter.TextAnimator.anyLetterVisible)
			{
				typeWriter.TextAnimator.SetVisibilityEntireText(false);
			}
			
			await speechBubble.AwaitOperations();
			_dialogueOverTokenSource = new CancellationTokenSource();
			PnSDebugging.Log($"Dialogue Started, Creating Token {_dialogueOverTokenSource.GetHashCode()}", category:"Dialogue", color:Color.yellow);
		}

		public override async YarnTask OnDialogueCompleteAsync()
		{
			_activeCharacter.Value = null;
			
			PnSDebugging.Log($"Dialogue Complete Triggered. Cleaning up ", category:"Dialogue", color:Color.yellow);
			
			if (_dialogueOverTokenSource != null)
			{
				_dialogueOverTokenSource.Cancel();
				_dialogueOverTokenSource = null;
			}

			if (this != null)
			{
				//await any lingering operations
				AwaitAndClose().Forget();
			}

			async YarnTask AwaitAndClose()
			{
				await speechBubble.AwaitOperations();
				bool noNewDialogueCheck = _dialogueOverTokenSource == null;
				//Make it close the dialogue box, but dialogue is already complete
				if (speechBubble.IsOpen && noNewDialogueCheck)
					await speechBubble.Close(CancellationToken.None);
			}
		}

		public override async YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken)
		{
			_activeCharacter.Value = null;
			await speechBubble.Close(cancellationToken.NextContentToken);
			var result = await base.RunOptionsAsync(dialogueOptions, cancellationToken);
			return result;
		}
	}
}