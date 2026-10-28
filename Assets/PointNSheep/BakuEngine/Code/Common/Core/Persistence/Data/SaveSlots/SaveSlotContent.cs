using System;
using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots
{
	[Serializable]
	public class SaveSlotContent
	{
		[SerializeReference]
		public List<IModuleSaveData> modules = new List<IModuleSaveData>();

		public static SaveSlotContent Default => new();
	}
}