namespace PointNSheep.BakuEngine.UI.MVC
{
	public interface IViewController<T> where T: IView
	{
		void OnSpawned()
		{
		}
	}
}