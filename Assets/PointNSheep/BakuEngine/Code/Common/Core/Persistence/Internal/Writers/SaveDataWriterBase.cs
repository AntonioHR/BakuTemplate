using System.Collections.Generic;
using System.Linq;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public abstract class SaveDataWriterBase<T>
	{
		private ISaveWriteHandle _writer;
		private readonly ISaveHandlesSource _handlesSource;
		private readonly IEnumerable<ISaveDataBeforeWriteProcessor<T>> _processors;

		protected SaveDataWriterBase(ISaveHandlesSource handlesSource, IEnumerable<ISaveDataBeforeWriteProcessor<T>> processors)
		{
			_handlesSource = handlesSource;
			_processors = processors;
		}

		protected abstract string BuildFileNameNoExtension();

		protected void SaveData(T data)
		{
			string filePath = BuildFileNameNoExtension();
			_writer = _handlesSource.Write(filePath);
			
			foreach (var processor in _processors.OrderByDescending(p=>p.Priority))
			{
				processor.Process(data);
			}
			_writer.Begin();
			_writer.Write(data);
			_writer.CommitAndSave();
		}
	}
}