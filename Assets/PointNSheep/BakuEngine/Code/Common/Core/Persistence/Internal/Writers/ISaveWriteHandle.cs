namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public interface ISaveWriteHandle
	{
		void Begin();
		void CommitAndSave();
		void Write<T>(T value);
	}
}