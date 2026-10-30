using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using Zenject;

namespace PointNSheep.BakuEngine.Collectibles
{
	public class ByChapterCollectibleSetValidator
	{
		private readonly ProjectChaptersInfoService _chaptersInfoService;
		private HashSet<CollectibleSetAsset> _includedAssets;

		public ByChapterCollectibleSetValidator(ProjectChaptersInfoService chaptersInfoService)
		{
			_chaptersInfoService = chaptersInfoService;
		}

		[Inject]
		private void Init()
		{
			_includedAssets =
				new HashSet<CollectibleSetAsset>(_chaptersInfoService.AllChapters.Select(c => c.CollectibleSetAsset));
		}


		public bool IsIncludedInGame(CollectibleSetAsset setAsset)
		{
			return _includedAssets.Contains(setAsset);
		}
		
	}
}