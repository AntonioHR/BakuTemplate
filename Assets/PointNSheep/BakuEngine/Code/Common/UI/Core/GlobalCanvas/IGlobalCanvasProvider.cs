using UnityEngine;

namespace PointNSheep.BakuEngine.UI
{
	public interface IGlobalCanvasProvider
	{
		Canvas GetCanvas(string id);
	}
}