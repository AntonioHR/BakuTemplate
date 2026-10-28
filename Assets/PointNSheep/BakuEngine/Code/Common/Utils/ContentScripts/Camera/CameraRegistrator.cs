using PointNSheep.BakuEngine.UI;
using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	[RequireComponent(typeof(Camera))]
	public class CameraRegistrator : ObjectRegistrator<Camera>
	{
		public override Camera GetObject()
		{
			return GetComponent<Camera>();
		}
	}
}