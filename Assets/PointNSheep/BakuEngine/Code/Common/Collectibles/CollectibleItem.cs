namespace PointNSheep.BakuEngine.Collectibles
{
	public class CollectibleItem
	{
		public CollectibleItem(ICollectibleSet set, string id)
		{
			Set = set;
			Id = id;
		}

		public ICollectibleSet Set { get; }
		public string Id { get; }
		
		public bool IsCollected => Set.IsCollected(Id);
		public void Collect() => Set.Collect(Id);
	}
}