using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.ItemPanel;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	[RequireComponent(typeof(SelectionGroup))]
	public class LevelSelectPopupView : PopupView
	{	
		
		[SerializeField] private ChapterSelectButton chapterSelectButtonPrefab;
		[SerializeField] private Transform chapterTabsContainer;
		[SerializeField] private ChapterPanelView chapterPanel;
		[SerializeField] private InputActionReference nextChapterAction;
		[SerializeField] private InputActionReference previousChapterAction;
		[SerializeField] private InputActionReference returnAction;
		[SerializeField] private UnityEvent onGameStarting;

		private ItemPanel<ChapterSelectButton, ChapterData> _chapterTabsPanel;
		private SelectionGroup _chapterSelectionGroup;
		[Inject]
		private IInstantiator _instantiator;

		private readonly InitializationBarrier _initialization = new InitializationBarrier();
		public IInitializationBarrier Initialization => _initialization;
		private List<ChapterData> _chapters;
		private bool _gameStartTrigered;
		public SelectionGroup ChapterSelectionGroup => _chapterSelectionGroup;
		public ChapterPanelView ChapterPanel => chapterPanel;
		public InputAction PreviousChapterAction => previousChapterAction.action;
		public InputAction NextChapterAction => nextChapterAction.action;
		
		public ChapterSelectButton GetChapterSelectElement(IChapterDefinition chapter) => 
			_chapterTabsPanel.Items.FirstOrDefault(i=>i.Data.ChapterDefinition == chapter);


		private void Awake()
		{
			_chapterSelectionGroup = GetComponent<SelectionGroup>();
			returnAction.action.Enable();
			returnAction.action.performed += OnReturnInput;
		}
		protected override void Start()
		{
			base.Start();
			_initialization.OnStarted();
		}

		public void Setup(IEnumerable<ChapterData> chapters)
		{
			_chapters = chapters.ToList();
			_chapterTabsPanel = new ItemPanel<ChapterSelectButton, ChapterData>(chapterSelectButtonPrefab, chapterTabsContainer, _instantiator, ItemPanelSpawnBehaviour.BeforePreSpawned);
			Refresh();
		}
		

		public void Refresh()
		{
			_chapterTabsPanel.Refresh(_chapters);
		}


		protected override void Cleanup()
		{
			base.Cleanup();
			_chapterTabsPanel?.Dispose();
			returnAction.action.performed -= OnReturnInput;
		}

		public void TrySelectChapter(IChapterDefinition chapter)
		{
			if(chapter == null)
				return;
			var button = GetChapterSelectElement(chapter);
			button?.Select();
			if (button != null)
				ChapterSelectionGroup.OnItemSelected(button);
		}


		private void OnReturnInput(InputAction.CallbackContext obj)
		{
			if(_gameStartTrigered)
				return;
			
			//Maybe in the future this could be done more automatically with focus targets
			var selection = EventSystem.current.currentSelectedGameObject;
			var isOnRoomPanel = selection != null && selection.GetComponentInParent<RoomPanel>() != null;
			if (isOnRoomPanel)
			{
				ChapterPanel.FocusOnSelectedRoom();
			}
			else
			{
				Close();
			}
		}

		public void OnGameStarting()
		{
			_gameStartTrigered = true;
			onGameStarting.Invoke();
		}
	}
}
