using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public class SaveSlotContentReader : SaveDataReaderBase<SaveSlotContent>, ISaveSlotContentLoader
	{
		private readonly ISaveFileNameBuilder _nameBuilder;
		private int _saveSlot;

		public SaveSlotContentReader(ISaveHandlesSource handlesSource,
			IEnumerable<ISaveDataAfterReadProcessor<SaveSlotContent>> processors,
			ISaveFileNameBuilder nameBuilder) : base(handlesSource, processors)
		{
			_nameBuilder = nameBuilder;
		}

		public SaveSlotContent LoadSlotContent(int index)
		{
			_saveSlot = index;
			return GetData(true);
		}

		protected override string BuildFileNameNoExtension()
		{
			return _nameBuilder.GetFileName(_saveSlot);
		}

		protected override SaveSlotContent GetDefault()
		{
			return new SaveSlotContent();
		}
	}
}