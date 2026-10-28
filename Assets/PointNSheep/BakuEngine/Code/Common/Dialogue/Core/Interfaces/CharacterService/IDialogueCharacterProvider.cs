namespace PointNSheep.Common.Dialogue
{
	public interface IDialogueCharacterProvider : IDialogueObjectProvider
	{
		DialogueCharacter GetCharacter(string id);
		bool TryGetCharacter(string id, out DialogueCharacter character);
		DialogueCharacter GetFallbackCharacter();
	}
}