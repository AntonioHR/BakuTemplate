using CI.QuickSave;
using PointNSheep.BakuEngine.Core.Persistence.Internal;

namespace PointNSheep.BakuEngine.Core.Persistence.QuickSave
{
	public class QuickSaveWriteHandle : ISaveWriteHandle
	{
		private readonly string _path;
		private readonly QuickSaveSettings _settings;
		private QuickSaveWriter _writer;

		public QuickSaveWriteHandle(string path, QuickSaveSettings settings)
		{
			_path = path;
			_settings = settings;
		}

		public void Begin()
		{
			_writer = QuickSaveWriter.Create(_path, _settings);
		}

		public void CommitAndSave()
		{
			_writer.Commit();
		}

		public void Write<T>(T value)
		{
			_writer.Write(typeof(T).FullName, value);
		}
	}
}