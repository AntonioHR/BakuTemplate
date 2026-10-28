using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.MVC;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	[UsedImplicitly]
	public class LevelSelectViewController : PopupViewViewController<LevelSelectPopupView>, IDisposable
	{
		private readonly LevelSelectPopupView _view;
		private readonly ChapterRoomPanelController _chapterRoomPanelController;
		private readonly ILevelSelectDataSource _dataSource;

		private List<ChapterData> _models;
		private ChapterSelection _selection;
		private readonly SignalBus _signalBus;
		private readonly ChapterLifecycleManager _lifecycleManager;
		private bool _triggeredChapterStart;
		public ChapterData SelectedElement => _selection.Selection;

		public LevelSelectViewController(
			LevelSelectPopupView view, 
			ChapterRoomPanelController chapterRoomPanelController, 
			SignalBus signalBus, ChapterLifecycleManager lifecycleManager, ILevelSelectDataSource dataSource)
		{
			_view = view;
			_chapterRoomPanelController = chapterRoomPanelController;
			_signalBus = signalBus;
			_lifecycleManager = lifecycleManager;
			_dataSource = dataSource;
		}

		public override void OnSpawned()
		{
			_models = new List<ChapterData>(_dataSource.AllChapters);
			_selection = new ChapterSelection(_models.Where(vm => vm.Unlocked).ToList());
			_view.Setup(_models);
			_view.ChapterSelectionGroup.SelectionChanged += OnChapterSelectionChanged;
			_view.TrySelectChapter(_selection.Selection.ChapterDefinition);
			_signalBus.Subscribe<StartChapterRequestedSignal>(OnChapterStartRequested);
		}

		public void Dispose()
		{
			_signalBus.Unsubscribe<StartChapterRequestedSignal>(OnChapterStartRequested);
			_view.ChapterSelectionGroup.SelectionChanged -= OnChapterSelectionChanged;
		}

		private void OnChapterSelectionChanged(ISelectionElement selection)
		{
			if (selection is ChapterSelectButton chapterButton)
			{
				Debug.Assert(chapterButton.Data.Unlocked);
				_chapterRoomPanelController.ShowChapter(chapterButton.Data);
				_selection.OnSelectionChanged(chapterButton.Data.ChapterDefinition);
			}
		}

		public void SelectNextChapter()
		{
			_view.TrySelectChapter(_selection.FindNextUnlockedChapter());
		}

		public void SelectPreviousChapter()
		{
			_view.TrySelectChapter(_selection.FindPreviousUnlockedChapter());
		}
		
		public void OnChapterStartRequested(StartChapterRequestedSignal obj)
		{
			if (_triggeredChapterStart)
				return;
			
			_triggeredChapterStart = true;

			_view.OnGameStarting();
			var chapter = obj.ChapterDefinition;
			var roomId = obj.StartingRoom?.RoomId;

			PnSDebugging.Assert(chapter != null, "Chapter is null!");
			AwaitableExtensions.FireAndForget(()=>
				_lifecycleManager.StartChapter(new ChapterStartParams(chapter, roomId)));
			// Close();
		}
	}
}