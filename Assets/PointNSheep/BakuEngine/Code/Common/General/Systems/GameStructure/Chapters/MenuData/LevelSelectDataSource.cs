using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Collectibles;
using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public abstract class LevelSelectDataSource<TBuilder, TRoom>  : ILevelSelectDataSource
		where TBuilder:RoomDataBuilder<TRoom>
		where TRoom : RoomData
	{
		private readonly IEnumerable<IChapterDefinition> _chapters;
		private readonly SessionChaptersInfoService _infoService;

		private readonly CollectibleService _collectibleService;

		private List<ChapterData> _allChapters;
		
		public IReadOnlyList<ChapterData> AllChapters => _allChapters;

		public LevelSelectDataSource(SessionChaptersInfoService infoService, IEnumerable<IChapterDefinition> chapters, CollectibleService collectibleService)
		{
			_infoService = infoService;
			_chapters = chapters;
			_collectibleService = collectibleService;
		}

		[Inject]
		public void Init()
		{
			Refresh();
		}

		public void Refresh()
		{
			_allChapters = _chapters.Select(BuildMenuData).ToList();
		}

		private ChapterData BuildMenuData(IChapterDefinition chapter)
		{
			var saveData = _infoService.GetChapterSaveData(chapter);
			var builder = GetBuilder(chapter, saveData, _collectibleService.GetSetFor(chapter.CollectibleSetAsset));
			var rooms = chapter.Rooms.Where(r=>r.CanBeStartingPoint).Select(builder.BuildRegularRoomData).ToList<RoomData>();
			var detourRooms = chapter.DetourRooms.Select(r => builder.BuildDetourRoomData(r, rooms)).ToList<RoomData>();
			
			return new ChapterData(chapter, saveData, rooms, detourRooms);
		}
		protected abstract TBuilder GetBuilder(IChapterDefinition chapter, ChapterSaveData saveData,
			ICollectibleSet collectibleSet);
	}
}