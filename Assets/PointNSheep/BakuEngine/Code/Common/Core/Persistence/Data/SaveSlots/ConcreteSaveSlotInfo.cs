using System;
using System.Collections.Generic;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots
{
	[Serializable]
	public class ConcreteSaveSlotInfo : ISaveSlotInfo
	{
		[SerializeField] private int index;
		[SerializeReference] [SerializeField] private List<ISaveSlotInfoModule> modules = new List<ISaveSlotInfoModule>();

		public ConcreteSaveSlotInfo() { }
		public ConcreteSaveSlotInfo(int index)
		{
			this.index = index;
		}

		public int Index
		{
			get => index;
			set => index = value;
		}

		public bool IsEmptySlot => false;
		public List<ISaveSlotInfoModule> Modules => modules;
		IReadOnlyList<ISaveSlotInfoModule> ISaveSlotInfo.InfoModules => modules;
		
	}
}