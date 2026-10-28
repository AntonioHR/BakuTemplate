using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public class SaveSlotContentWriter : SaveDataWriterBase<SaveSlotContent>
	{
		private readonly ISaveFileNameBuilder _nameBuilder;
		private int _index;

		public SaveSlotContentWriter(ISaveHandlesSource handlesSource,
			IEnumerable<ISaveDataBeforeWriteProcessor<SaveSlotContent>> processors,
			ISaveFileNameBuilder nameBuilder) : base(handlesSource, processors)
		{
			_nameBuilder = nameBuilder;
		}

		protected override string BuildFileNameNoExtension()
		{
			return _nameBuilder.GetFileName(_index);
		}
		public void SaveContent(SaveSlotContent header, int index)
		{
			this._index = index;
			SaveData(header);
		}
	}
}