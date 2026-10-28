namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public interface ISaveHandlesSource
	{
		ISaveReadHandle Read(string path);
		ISaveWriteHandle Write(string path);
		bool Exists(string path);
	}
}