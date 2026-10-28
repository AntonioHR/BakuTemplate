using UnityEngine;

namespace PointNSheep.BakuEngine.Dialogue
{
	[CreateAssetMenu(menuName = "BakuEngine/Dialogue/ExportOperations/CharacterName")]
	public class CharacterNameLineOperation : DialogueLineOperation
	{
		public override DialogueLineProcessor GetExportProcessor(DialogueFile file)
		{
			return new CharacterNameLineExportProcessor(file);
		}
		public override DialogueLineProcessor GetImportProcessor(DialogueFile file)
		{
			return new CharacterNameLineImportProcessor(file);
		}
	}
}