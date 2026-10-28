using PointNSheep.BakuEngine.GameStructure.Chapters;
using UnityEngine;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public interface IChapterCompletePresenter
	{
		Awaitable PresentChapterComplete();
	}
}