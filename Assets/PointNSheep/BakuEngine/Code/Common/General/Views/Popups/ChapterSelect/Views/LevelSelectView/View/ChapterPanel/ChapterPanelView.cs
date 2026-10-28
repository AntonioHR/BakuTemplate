using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.Input;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.ItemPanel;
using PointNSheep.BakuEngine.UI.SelectionGroup;
using PointNSheep.BakuEngine.Wait;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Zenject;

namespace PointNSheep.BakuEngine.Views.ChapterSelect.LevelSelectView
{
	[RequireComponent(typeof(SelectionGroup))]
	public class ChapterPanelView : MonoBehaviour
	{
		public event Action<RoomData> RoomSelected;
		public event Action PlayRequested;
		[SerializeField] private RoomSelectButton roomSelectButtonPrefab;
		[SerializeField] private Transform roomsContainer;
		[SerializeField] private RoomPanel roomPanel;

		private SelectionGroup _selectionGroup;
		private ItemPanel<RoomSelectButton, RoomData> _itemPanel;
		[Inject]
		private SignalBus _signalBus;

		[Inject] private IControlSchemeSource _controlSchemeSource;

		public RoomPanel RoomPanel => roomPanel;

		[Inject]
		public void Construct(IInstantiator instantiator)
		{
			_signalBus.Subscribe<RoomSelectionSubmitSignal>(OnRoomSubmit);
			_itemPanel = new ItemPanel<RoomSelectButton, RoomData>(roomSelectButtonPrefab, roomsContainer, instantiator);
			roomPanel.PlayButton.onClick.AddListener(() => PlayRequested?.Invoke());
		}

		private void Awake()
		{
			_selectionGroup = GetComponent<SelectionGroup>();
			_selectionGroup.SelectionChanged += OnSelectionChanged;
		}
		private void OnDestroy()
		{
			_selectionGroup.SelectionChanged -= OnSelectionChanged;
			_signalBus.Unsubscribe<RoomSelectionSubmitSignal>(OnRoomSubmit);
			_itemPanel?.Dispose();
		}
		public void Refresh(IEnumerable<RoomData> rooms)
		{
			_itemPanel.Refresh(rooms);
			RoomPanel.Refresh(null);
			EventSystem.current.SetSelectedGameObject(null);
			CoroutineWait.OneFrameThenDo(() =>
			{
				EventSystem.current.SetSelectedGameObject(_itemPanel.Items.First().gameObject);
			}, this);
		}

		private void OnSelectionChanged(ISelectionElement selection)
		{
			if (selection is RoomSelectButton roomButton)
			{
				RoomSelected?.Invoke(roomButton.Data);
			}
		}


		private void OnRoomSubmit()
		{
			if(_controlSchemeSource.ActiveControlScheme == ControlSchemeId.Gamepad)
				FocusOnPlay();
		}
		public void FocusOnPlay()
		{
			EventSystem.current.SetSelectedGameObject(roomPanel.PlayButton.gameObject);
		}


		public void FocusOnSelectedRoom()
		{
			var button = _itemPanel.Items.FirstOrDefault(i => ReferenceEquals(i, _selectionGroup.Selection));

			EventSystem.current.SetSelectedGameObject(button?.gameObject);
		}
	}
}
