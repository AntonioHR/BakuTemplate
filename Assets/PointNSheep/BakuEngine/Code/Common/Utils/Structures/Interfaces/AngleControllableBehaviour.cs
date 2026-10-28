using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public abstract class AngleControllableBehaviour : MonoBehaviour, IAngleControllable
	{
		public bool Locked { get; set; }
        
		public abstract void SetAngle(float value);
        
	}
}