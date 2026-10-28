using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public class AddModuleDataSaveSlotProcessor : IBeforeGameSaveProcessor<ConcreteSaveSlotInfo>
	{
		private readonly IEnumerable<ISaveSlotInfoGenerator> _infoSources;

		public AddModuleDataSaveSlotProcessor(IEnumerable<ISaveSlotInfoGenerator> infoSources)
		{
			_infoSources = infoSources;
		}

		public void Process(ConcreteSaveSlotInfo data)
		{
			
			Debug.Log($"Adding Save Slot Data from sources:\n{string.Join('\n', _infoSources.Select(p=>p.GetType().Name))}");
			data.Modules.AddRange(_infoSources.Select(s=>s.GenerateInfoModule()));
		}
	}
}