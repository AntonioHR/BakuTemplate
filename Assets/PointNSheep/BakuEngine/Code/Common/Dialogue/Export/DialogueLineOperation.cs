using UnityEngine;

namespace PointNSheep.BakuEngine.Dialogue
{

	public abstract class DialogueLineOperation : ScriptableObject
	{
		public abstract DialogueLineProcessor GetExportProcessor(DialogueFile file);
		public abstract DialogueLineProcessor GetImportProcessor(DialogueFile file);

	}
}