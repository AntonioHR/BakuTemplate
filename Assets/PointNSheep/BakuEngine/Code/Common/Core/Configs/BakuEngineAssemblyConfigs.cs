using System.Reflection;
using UnityEngine;

namespace PointNSheep.BakuEngine.Common.Core
{
	[CreateAssetMenu(
		menuName = "BakuEngine/Configs/Assembly Configs"
	)]
	public class BakuEngineAssemblyConfigs : BakuConfigs
	{
		public Assembly Assembly;
	}
}