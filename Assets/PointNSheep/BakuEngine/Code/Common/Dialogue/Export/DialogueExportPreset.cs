using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.Dialogue
{
	[CreateAssetMenu(menuName = "BakuEngine/Dialogue/Export Preset")]
	public class DialogueExportPreset : ScriptableObject
	{
		public List<DialogueLineOperation> operations = new List<DialogueLineOperation>();

	}
}