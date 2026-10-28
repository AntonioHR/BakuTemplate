using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Combat.CombatStats.UI
{
	public class SimpleScalerBar : MonoBehaviour
	{
		[SerializeReference]
		public IScaler[] scalers;

		public void Refresh(float current, float max) => Refresh(current / max);
		public void Refresh(float fill)
		{
			foreach (var s in scalers)
			{
				s.Refresh(fill);
			}
		}
	}
}