using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI;
using UnityEngine;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class BasicTrialChapterEndPresenter : IChapterCompletePresenter
	{
		private PopupSpawnService _popupSpawnService;
		private readonly IChapterDefinition _chapterDefinition;

		public BasicTrialChapterEndPresenter(PopupSpawnService popupSpawnService, IChapterDefinition chapterDefinition)
		{
			_popupSpawnService = popupSpawnService;
			_chapterDefinition = chapterDefinition;
		}

		public async Awaitable PresentChapterComplete()
		{
			var viewController = _popupSpawnService.SpawnPopupView<BasicTrialChapterEndViewController, BasicTrialChapterEndPopupView>();
			await viewController.ShowResult(_chapterDefinition);
		}
	}
}