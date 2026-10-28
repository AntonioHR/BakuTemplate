using System;
using PointNSheep.BakuEngine.Core.Persistence;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.ItemPanel;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Views
{
	public class SaveSlotPopupView : PopupView, IDisposable
	{
		public event Action<ISaveSlotInfo> SaveSlotSelected;
		public event Action<ISaveSlotInfo> SaveSlotDeleteRequested;
		
		public Transform elementsContainer;
		public SaveSlotElement elementPrefab;
		public LocalizedConfirmationTextPreset deleteConfirmationText;
		[Inject] private ISaveAccountHeaderProvider _saveAccountHeaderProvider;
		[Inject] private IInstantiator _instantiator;
		[Inject] private SignalBus _signalBus;
		
		private ItemPanel<SaveSlotElement, ISaveSlotInfo> _saveSlotPanel;

		protected override void Start()
		{
			base.Start();
			Debug.Log($"Getting Saves from {_saveAccountHeaderProvider.GetType().Name}");
			_saveSlotPanel = new ItemPanel<SaveSlotElement, ISaveSlotInfo>(elementPrefab, elementsContainer, _instantiator);
			Refresh(true);
		}

		public void Refresh(bool forceReload = false)
		{
			var slots = _saveAccountHeaderProvider.GetSaveHeader(forceReload).saveSlots;
			_saveSlotPanel.Refresh(slots);
		}


		[Inject]
		private void Inject()
		{
			_signalBus.Subscribe<SaveSlotSelectedSignal>(OnSaveSlotViewSelected);
			_signalBus.Subscribe<SaveSlotDeleteRequestSignal>(OnSaveSlotDeleteRequest);
		}
		public void Dispose()
		{
			_signalBus.Unsubscribe<SaveSlotSelectedSignal>(OnSaveSlotViewSelected);
			_signalBus.Unsubscribe<SaveSlotDeleteRequestSignal>(OnSaveSlotDeleteRequest);
		}

		private void OnSaveSlotViewSelected(SaveSlotSelectedSignal obj)
		{
			SaveSlotSelected?.Invoke(obj.SaveSlot);
		}
		private void OnSaveSlotDeleteRequest(SaveSlotDeleteRequestSignal obj)
		{
			SaveSlotDeleteRequested?.Invoke(obj.SaveSlot);
		}

	}
}