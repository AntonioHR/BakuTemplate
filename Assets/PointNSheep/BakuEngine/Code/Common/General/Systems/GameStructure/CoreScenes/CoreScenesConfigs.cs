using PointNSheep.BakuEngine.Common.Core;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.CoreScenes
{
	[CreateAssetMenu(menuName = "BakuEngine/Configs/Core Scenes")]
	public class CoreScenesConfigs : BakuConfigs
	{
		[Scene]
		public string bootScene;
		[Scene]
		public string mainMenuScene;
		[Scene]
		public string sessionContextScene;
		[Scene]
		public string sessionRootScene;
	}
}