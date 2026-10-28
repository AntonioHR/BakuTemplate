using System.Threading.Tasks;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public interface IChapterTransitionsPresenter
	{
		Awaitable PresentEnterChapter();
		Awaitable PresentExitChapter();
		Awaitable PresentEnterChapterSelect();
		Awaitable PresentChapterResetComplete()
		{
			return PresentEnterChapter();
		}
		Awaitable PresentChapterResetStart()
		{
			return PresentExitChapter();
		}
	}
}