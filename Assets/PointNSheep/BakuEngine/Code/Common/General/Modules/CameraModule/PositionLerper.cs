using UnityEngine;

namespace PointNSheep.BakuEngine.CameraModule
{
	public abstract class PositionLerper : MonoBehaviour
	{
		public abstract float GetLerp(Vector3 position);
	}
}