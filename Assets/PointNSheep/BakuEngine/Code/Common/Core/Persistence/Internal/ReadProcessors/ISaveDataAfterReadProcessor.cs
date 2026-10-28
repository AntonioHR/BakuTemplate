namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public interface ISaveDataAfterReadProcessor<in T>
	{
		//From higher to lower number
		int Priority => 0;
		void Process(T data);
	}
}