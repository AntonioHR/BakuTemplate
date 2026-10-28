using System;
using System.Collections.Generic;
using System.Diagnostics;
using PointNSheep.BakuEngine.Core.Persistence.Data.HeaderData;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.GameStructure.GameSessions;
using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Core.Persistence.Prototyping
{
	public class MockPlayerName : ISaveSlotInfoGenerator
	{
		private readonly IActiveSaveSlotSource _slotSource;
		private readonly Parameters _parameters;

		public MockPlayerName(Parameters parameters, IActiveSaveSlotSource slotSource)
		{
			_parameters = parameters;
			_slotSource = slotSource;
		}

		public ISaveSlotInfoModule GenerateInfoModule()
		{
			var saveSlot = _slotSource.ActiveSaveSlot;
			var oldModule = saveSlot.GetHeaderInfoModule<PlayerNameInfoModule>();
			if (oldModule != null && !string.IsNullOrEmpty(oldModule.PlayerName))
				return oldModule;
			return new PlayerNameInfoModule()
			{
				PlayerName = GetName()
			};
		}

		private string GetName()
		{
			Debug.Assert(_slotSource.ActiveSaveSlotIndex != null, "_slotIndexSource.ActiveSaveSlot != null");
			int index = _slotSource.ActiveSaveSlotIndex.Value;
			if (_parameters.randomize)
			{
				return _parameters.names.GetRandomItem();
			}
			else
			{
				return _parameters.names[index % _parameters.names.Count];
			}
		}

		[Serializable]
		public class Parameters
		{
			public bool randomize;
			public List<string> names;
		}
	}
}