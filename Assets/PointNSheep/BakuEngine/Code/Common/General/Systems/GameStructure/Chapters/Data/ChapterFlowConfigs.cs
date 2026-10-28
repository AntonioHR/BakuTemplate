using PointNSheep.BakuEngine.Common.Core;
using TriInspector;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	[CreateAssetMenu(menuName = "BakuEngine/Configs/Chapter Flow")]
	public class ChapterFlowConfigs : BakuConfigs
	{
		[Scene]
		public string chapterContextScene;
	}
}