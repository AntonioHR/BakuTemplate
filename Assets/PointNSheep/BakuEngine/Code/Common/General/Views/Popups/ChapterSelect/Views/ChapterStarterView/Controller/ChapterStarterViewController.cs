using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.ChapterStarterView
{
	public class ChapterStarterViewController : PopupViewViewController<ChapterStarterPopupView>, IDisposable
	{
		private readonly ChapterStarterPopupView _popupView;
		private readonly ChapterLifecycleManager _lifecycleManager;
		private readonly SignalBus _signalBus;
		private List<ChapterData> _viewModels;
		private readonly ILevelSelectDataSource _dataSource;

		public ChapterStarterViewController(ChapterStarterPopupView popupView, ChapterLifecycleManager lifecycleManager, SignalBus signalBus, IEnumerable<IChapterDefinition> chapters, ILevelSelectDataSource dataSource)
		{
			_popupView = popupView;
			_lifecycleManager = lifecycleManager;
			_signalBus = signalBus;
			_dataSource = dataSource;
			Debug.Log("ChapterSelectController Created");
		}
		

		[Inject]
		private void Init()
		{
			_signalBus.Subscribe<StartChapterRequestedSignal>(OnChapterSelected);
			_viewModels = _dataSource.AllChapters.ToList();
			_popupView.Setup(_viewModels);
		}

		public void Dispose()
		{
			_signalBus.Unsubscribe<StartChapterRequestedSignal>(OnChapterSelected);
		}

		public void OnChapterSelected(StartChapterRequestedSignal obj)
		{
			var chapter = obj.ChapterDefinition;

			AwaitableExtensions.FireAndForget(()=>
					_lifecycleManager.StartChapter(new ChapterStartParams(chapter, obj.StartingRoom?.RoomId)));
			Close();
		}
	}
}