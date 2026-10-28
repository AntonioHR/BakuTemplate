using System;
using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots
{
	[Serializable]
	public class SaveAccountHeader
	{
		[SerializeReference]
		public List<ISaveSlotInfo> saveSlots = new List<ISaveSlotInfo>();
	}
}