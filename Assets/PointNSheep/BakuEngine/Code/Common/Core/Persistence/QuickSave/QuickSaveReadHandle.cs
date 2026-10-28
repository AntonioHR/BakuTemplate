using CI.QuickSave;
using PointNSheep.BakuEngine.Core.Persistence.Internal;

namespace PointNSheep.BakuEngine.Core.Persistence.QuickSave
{
	
	public class QuickSaveReadHandle : ISaveReadHandle
	{
		private readonly string _path;
		private readonly QuickSaveSettings _settings;
		private QuickSaveReader _reader;

		public QuickSaveReadHandle(string path, QuickSaveSettings settings)
		{
			_path = path;
			_settings = settings;
		}

		public void Begin()
		{
			_reader = QuickSaveReader.Create(_path, _settings);
		}

		public void Close()
		{
			//No need to do anything here
		}

		public T Read<T>()
		{
			return _reader.Read<T>();
		}

		public bool TryRead<T>(out T result)
		{
			try
			{
				result = Read<T>();
				return true;
			}
			catch
			{
				result = default;
				return false;
			}
		}
	}
}