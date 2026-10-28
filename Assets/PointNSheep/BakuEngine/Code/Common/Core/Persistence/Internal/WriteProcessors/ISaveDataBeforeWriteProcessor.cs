namespace PointNSheep.BakuEngine.Core.Persistence.Internal
{
	public interface ISaveDataBeforeWriteProcessor<in T>
	{
		int Priority => 0;
		void Process(T data);
	}
}