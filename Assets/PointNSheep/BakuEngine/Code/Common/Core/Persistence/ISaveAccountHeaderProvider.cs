using System.Collections.Generic;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;

namespace PointNSheep.BakuEngine.Core.Persistence
{
	public interface ISaveAccountHeaderProvider
	{
		public SaveAccountHeader GetSaveHeader(bool forceReload = false);
	}
	
}