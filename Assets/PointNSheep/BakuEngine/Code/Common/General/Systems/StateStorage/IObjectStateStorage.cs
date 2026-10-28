namespace PointNSheep
{
	public interface IObjectStateStorage
	{
		T GetValueOrCreateDefault<T>(string id, T state);
		void SetValue<T>(string id, T state);
	}
}