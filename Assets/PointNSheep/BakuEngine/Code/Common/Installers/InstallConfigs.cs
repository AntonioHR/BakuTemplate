using System.Linq;
using PointNSheep.BakuEngine.Common.Core;
using PointNSheep.BakuEngine.Debugging;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Installers
{
	public static class InstallConfigs
	{
		public static void BindBakuConfigs(this DiContainer container)
		{
			var allConfigs = Resources.LoadAll<BakuConfigs>("BakuConfigs");
			PnSDebugging.Log($"Found {allConfigs.Length} BakuConfigs:\n{string.Join("\n", allConfigs.Select(c=>$"-{c.GetType().Name}: {c.name}"))}");
			foreach (var bakuConfig in allConfigs)
			{
				container.Bind(bakuConfig.GetType()).FromInstance(bakuConfig).AsSingle();
			}
			
		}
	}
}