namespace PointNSheep.Common.Dialogue
{
	public interface IDialogueObjectRepository
	{
		void RegisterDialogueObject(DialogueObject dialogueObject, string id);
		void RemoveDialogueObject(string id);
	}
}