using System;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.Core.Persistence.Internal;
using PointNSheep.BakuEngine.Core.Persistence.Signals;
using PointNSheep.BakuEngine.UI;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Views
{
	public class SaveSlotPopupViewController : PopupViewViewController<SaveSlotPopupView>, IDisposable
	{
		private readonly PopupSpawnService _popupSpawn;
		private readonly SignalBus _signalBus;

		public SaveSlotPopupViewController(PopupSpawnService popupSpawn, SignalBus signalBus)
		{
			_popupSpawn = popupSpawn;
			_signalBus = signalBus;
		}

		public event Action<ISaveSlotInfo> SaveSlotSelected;
		public event Action<ISaveSlotInfo> SaveSlotDeleteRequested;

		#region Initialization and Cleanup
		protected override void Initialize()
		{
			//View Events
			View.SaveSlotSelected += View_SaveSlotSelected;
			View.SaveSlotDeleteRequested += View_SaveSlotDeleteRequested;
			//System Signals
			_signalBus.Subscribe<SaveAccountsChangedSignal>(OnSaveAccountsChanged);
		}
		void IDisposable.Dispose()
		{
			_signalBus.Unsubscribe<SaveAccountsChangedSignal>(OnSaveAccountsChanged);
		}
		#endregion

		public async Awaitable<ISaveSlotInfo> SelectSaveSlot()
		{
			var tcs = new AwaitableCompletionSource<ISaveSlotInfo>();
			
			this.SaveSlotSelected += (saveSlot) => tcs.SetResult(saveSlot);
			this.Closed += SetNoResult;

			var result = await tcs.Awaitable;
			this.Closed -= SetNoResult;
			return result;

			void SetNoResult()
			{
				tcs.SetResult(null);
			}
		}

		#region System Events
		private void OnSaveAccountsChanged(SaveAccountsChangedSignal obj)
		{
			View.Refresh(forceReload: true);
		}
		#endregion
		#region View Events
		private void View_SaveSlotSelected(ISaveSlotInfo obj)
		{
			SaveSlotSelected?.Invoke(obj);
			SaveSlotSelected = null;
			CloseNoEffects();
		}
		private void View_SaveSlotDeleteRequested(ISaveSlotInfo obj)
		{
			TryDelete(obj).FireAndForget();
		}
		#endregion
		#region Helpers
		private async Awaitable TryDelete(ISaveSlotInfo saveSlot)
		{
			
			var confirmation = _popupSpawn.SpawnPopupView<GenericConfirmationPopupViewController, GenericConfirmationPopupView>();

			var confirmed = await confirmation.ShowAsync(View.deleteConfirmationText, highlightConfirmButton: true);
			if (confirmed)
			{
				SaveSlotDeleteRequested?.Invoke(saveSlot);	
			}
		}
		#endregion
	}
}