using CI.QuickSave;
using CI.QuickSave.Core.Storage;
using PointNSheep.BakuEngine.Core.Persistence.Internal;

namespace PointNSheep.BakuEngine.Core.Persistence.QuickSave
{
	public class QuickSaveHandlesSource : ISaveHandlesSource
	{
		private readonly QuickSaveSettings _settings = new QuickSaveSettings();

		public ISaveReadHandle Read(string path)
		{
			return new QuickSaveReadHandle(path, _settings);
		}

		public ISaveWriteHandle Write(string path)
		{
			return new QuickSaveWriteHandle(path, _settings);
		}

		public bool Exists(string path)
		{
			return QuickSaveRaw.Exists(FileAccess.GetPathFromBase(path));
		}
	}
	
}