namespace PointNSheep.BakuEngine.UI.ItemPanel
{
	public interface IPanelElement<in TData>
	{
		public void OnSpawned()
		{
		}

		public void Refresh(TData data);
	}
}