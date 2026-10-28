using Yarn.Unity;

namespace PointNSheep.Common.Dialogue
{
	public interface ICharacterAllocationHandler
	{
		void SetCharBusy(DialogueCharacter character, DialogueRunner runner);
		void ClearBusyChars(DialogueRunner key);
	}
}