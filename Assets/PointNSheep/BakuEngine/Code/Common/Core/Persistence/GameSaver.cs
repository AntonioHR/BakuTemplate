using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.Core.Persistence.Internal;
using PointNSheep.BakuEngine.GameStructure.GameSessions;
using UnityEngine;

namespace PointNSheep.BakuEngine.Core.Persistence
{
	public class GameSaver : IGameSaver
	{
		public event Action WillSaveGame;
		
		private readonly SaveSlotHeaderWriter _headerWriter;
		private readonly SaveSlotContentWriter _contentWriter;
		private readonly IActiveSaveSlotSource _source;
		private readonly IEnumerable<IBeforeGameSaveProcessor<ConcreteSaveSlotInfo>> _processors;
		private readonly IEnumerable<ISaveDataGenerator> _saveDataSources;
		private int _index;

		public GameSaver(SaveSlotContentWriter contentWriter,
			IActiveSaveSlotSource source,
			IEnumerable<IBeforeGameSaveProcessor<ConcreteSaveSlotInfo>> processors,
			IEnumerable<ISaveDataGenerator> saveDataSources, SaveSlotHeaderWriter headerWriter)
		{
			_contentWriter = contentWriter;
			_source = source;
			_processors = processors;
			_saveDataSources = saveDataSources;
			_headerWriter = headerWriter;
		}


		public void SaveGame()
		{
			Debug.Assert(_source.ActiveSaveSlotIndex != null);
			_index = _source.ActiveSaveSlotIndex.Value;
			WillSaveGame?.Invoke();
			SaveHeader();
			SaveContent();
		}

		private void SaveContent()
		{
			var content = new SaveSlotContent();

			foreach (var dataSource in _saveDataSources)
			{
				content.modules.Add(dataSource.GenerateSaveData());
			}
			
			_contentWriter.SaveContent(content, _index);
		}

		private void SaveHeader()
		{
			var newSlot = new ConcreteSaveSlotInfo(_index);

			Debug.Log($"Running Header Processors:\n{string.Join('\n', _processors.Select(p=>p.GetType().Name))}");
			foreach (var processor in _processors.OrderByDescending(p=>p.Priority))
			{
				processor.Process(newSlot);
			}
			_headerWriter.Write(_index, newSlot);
		}
	}
}