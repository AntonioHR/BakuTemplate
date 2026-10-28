using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.Common.Core
{
	[CreateAssetMenu(
		menuName = "BakuEngine/Configs/Editor Configs"
	)]
	public class BakuEngineEditorConfigs : ScriptableObject
	{
		[Scene]
		public string sessionContextScene;
		
		
		[Scene]
		public string chapterContextScene;
	}
}