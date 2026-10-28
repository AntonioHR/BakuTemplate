using System;

namespace PointNSheep.BakuEngine.UI.MVC
{
	public interface IView
	{
		void Close()
		{
			throw new Exception("This view cannot be closed this way");
		}
	}
}