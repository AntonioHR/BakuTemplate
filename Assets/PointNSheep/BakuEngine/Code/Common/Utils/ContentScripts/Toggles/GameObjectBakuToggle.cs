using UnityEngine;

namespace PointNSheep.BakuEngine.Utils
{
	public class GameObjectBakuToggle : BakuToggleBase
	{
		public GameObject[] targets;
        
		public GameObject[] targetsInverted;

		protected override void Init(bool state)
		{
		}

		protected override void Refresh(bool value)
		{
			foreach (var target in targets)
			{
				target.SetActive(value);
			}
            
			foreach (var target in targetsInverted)
			{
				target.SetActive(!value);
			}

		}
	}
}