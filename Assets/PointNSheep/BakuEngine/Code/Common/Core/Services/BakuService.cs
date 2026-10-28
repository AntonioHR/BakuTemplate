using PointNSheep.BakuEngine.Common.Core;

namespace PointNSheep.BakuEngine.Core
{
	public abstract class BakuService
	{
	}
	public abstract class BakuService<T>: BakuService where T: BakuConfigs
	{
		protected readonly T Configs;

		protected BakuService(T configs)
		{
			this.Configs = configs;
		}
	}
}