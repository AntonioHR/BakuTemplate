using System.Collections.Generic;
using System.Linq;

namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	
	public abstract class SaveDataReaderBase<T>
	{
		private T _dataCache;
		private ISaveReadHandle _reader;
		private readonly ISaveHandlesSource _handlesSource;
		private readonly IEnumerable<ISaveDataAfterReadProcessor<T>> _processors;

		protected SaveDataReaderBase(ISaveHandlesSource handlesSource, IEnumerable<ISaveDataAfterReadProcessor<T>> processors)
		{
			_handlesSource = handlesSource;
			_processors = processors;
		}

		protected abstract string BuildFileNameNoExtension();

		protected abstract T GetDefault();

		protected T GetData(bool forceReload = false)
		{
			if (_dataCache == null || forceReload)
			{
				//Set to default in case no data is found
				_dataCache = GetDefault();
				
				string filePath = BuildFileNameNoExtension();
				if (_handlesSource.Exists(filePath))
				{
					_reader = _handlesSource.Read(filePath);
					_reader.Begin();
					_dataCache = _reader.Read<T>();
					_reader.Close();
				}
				

				foreach (var processor in _processors.OrderByDescending(p=>p.Priority))
				{
					processor.Process(_dataCache);
				}
			}
			return _dataCache;
		}
	}
}