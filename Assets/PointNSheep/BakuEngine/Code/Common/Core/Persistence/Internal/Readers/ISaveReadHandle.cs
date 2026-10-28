namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public interface ISaveReadHandle
	{
		void Begin();
		void Close();
		T Read<T>();
		public bool TryRead<T>(out T result);
	}
}