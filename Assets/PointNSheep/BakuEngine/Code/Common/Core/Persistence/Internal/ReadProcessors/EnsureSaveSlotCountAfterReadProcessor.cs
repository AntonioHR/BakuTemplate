using System.Linq;
using PointNSheep.BakuEngine.Core.Persistence.Configs;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public class EnsureSaveSlotCountAfterReadProcessor : ISaveDataAfterReadProcessor<SaveAccountHeader>
	{
		private readonly PersistenceConfigs _configs;

		public EnsureSaveSlotCountAfterReadProcessor(PersistenceConfigs configs)
		{
			_configs = configs;
		}

		public void Process(SaveAccountHeader data)
		{
			for (int i = 0; i < _configs.saveSlotCount; i++)
			{
				if (data.saveSlots.All(s => s.Index != i))
				{
					data.saveSlots.Add( new EmptySaveSlotInfo(i));
				}
			}
			Debug.Assert(data.saveSlots.Count == _configs.saveSlotCount);
			data.saveSlots = data.saveSlots.OrderBy(s => s.Index).ToList();
		}
	}
}