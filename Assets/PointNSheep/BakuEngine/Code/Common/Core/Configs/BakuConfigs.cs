using System.Linq;
using UnityEngine;

namespace PointNSheep.BakuEngine.Common.Core
{
	public abstract class BakuConfigs : ScriptableObject
	{
		public static T FindByResource<T>() where T : BakuConfigs
		{
			return Resources.LoadAll<T>("BakuConfigs").FirstOrDefault();
		}
	}
}