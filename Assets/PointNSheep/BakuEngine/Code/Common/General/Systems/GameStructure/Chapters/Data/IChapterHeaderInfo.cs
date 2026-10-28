using UnityEngine;
using UnityEngine.Localization;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public interface IChapterHeaderInfo
	{
		LocalizedString Title { get; }
		Sprite Icon { get; }
		Color Color { get; }
	}
}