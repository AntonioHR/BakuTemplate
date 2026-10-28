namespace PointNSheep.Common.Dialogue
{
	public interface IDialogueObjectProvider
	{
		bool DialogueObjectExists(string objectId);
		DialogueObject GetDialogueObject(string id);
	}
}