using Eflatun.SceneReference;
using PointNSheep.BakuEngine.Common.Core;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.CoreScenes
{
	[CreateAssetMenu(menuName = "BakuEngine/Configs/Core Scenes")]
	public class CoreScenesConfigs : BakuConfigs
	{
		public SceneReference bootScene;
		public SceneReference mainMenuScene;
		public SceneReference sessionContextScene;
		public SceneReference sessionRootScene;
	}
}