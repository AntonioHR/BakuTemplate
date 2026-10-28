using PointNSheep.Common.Dialogue;
using UnityEngine;
using Yarn.Unity;
using Zenject;

namespace PointNSheep.BakuEngine.Dialogue.Core.UI.DialoguePresenters
{
	public class BakuOptionsPresenter : DialoguePresenterBase
	{
		[SerializeField] private SpeechBubble speechBubble;
		[SerializeField] private DialogueOptionsPanel optionsPanel;
		[SerializeField] private string playerCharacterId = "Player";
		[Inject]
		private IDialogueCharacterProvider _characterProvider;

		public override async YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, LineCancellationToken cancellationToken)
		{
			if (YarnUtils.OptionsInvalid(dialogueOptions))
				return null;
			var choiceTask = optionsPanel.RunOptions(dialogueOptions, autoClear: false);

			var player = _characterProvider.GetCharacter(playerCharacterId);
			await speechBubble.SwitchToCharacter(player, cancellationToken.NextContentToken);

			var option = await choiceTask;
			//Spawn Elements

			speechBubble.CloseInstantly();
			optionsPanel.Clear();
			return option;
		}

		#region Unused Overrides
		public override async YarnTask OnDialogueStartedAsync()
		{
			if (speechBubble.IsOpen)
			{
				speechBubble.CloseInstantly();
			}
		}

		public override YarnTask OnDialogueCompleteAsync()
		{
			if(speechBubble.IsOpen)
				speechBubble.CloseInstantly();
			return YarnTask.CompletedTask;
		}
		public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
		{
			return YarnTask.CompletedTask;
		}
		#endregion
	}
}