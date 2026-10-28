using System;
using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots
{
	[Serializable]
	public class EmptySaveSlotInfo : ISaveSlotInfo
	{
		[SerializeField] private int index;

		public EmptySaveSlotInfo() { }
		public EmptySaveSlotInfo(int index)
		{
			this.index = index;
		}

		public int Index
		{
			get => index;
			set => index = value;
		}

		public bool IsEmptySlot => true;
		public IReadOnlyList<ISaveSlotInfoModule> InfoModules { get; private set; } = new List<ISaveSlotInfoModule>();
	}
}