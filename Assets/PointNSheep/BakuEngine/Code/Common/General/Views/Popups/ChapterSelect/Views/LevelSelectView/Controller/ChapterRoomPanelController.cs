using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Collectibles;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.LinearWorlds;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	public class ChapterRoomPanelController
	{
		private readonly ChapterPanelView _view;
		private readonly SignalBus _signalBus;
		private readonly SessionChaptersInfoService _sessionChaptersInfoService;
		private readonly CollectibleService _collectiblesService;
		public ChapterData Chapter { get; private set; }

		public RoomData SelectedRoom { get; private set; }

		public ChapterRoomPanelController(ChapterPanelView view, SignalBus signalBus, SessionChaptersInfoService sessionChaptersInfoService, CollectibleService collectiblesService)
		{
			_view = view;
			_signalBus = signalBus;
			_sessionChaptersInfoService = sessionChaptersInfoService;
			_collectiblesService = collectiblesService;
		}
		[Inject]
		private void Init()
		{
			_view.RoomSelected += ShowRoom;
			_view.RoomPanel.PlayButton.onClick.AddListener(OnPlayClicked);
		}

		private void OnPlayClicked()
		{
			_signalBus.Fire(new StartChapterRequestedSignal(Chapter.ChapterDefinition, SelectedRoom.RoomDef));	
		}


		private void ShowRoom(RoomData obj)
		{
			SelectedRoom = obj;
			_view.RoomPanel.Refresh(obj);
		}

		public void ShowChapter(ChapterData chapter)
		{
			Chapter = chapter;
			_view.Refresh(Chapter.AllRooms);
		}
	}
}
