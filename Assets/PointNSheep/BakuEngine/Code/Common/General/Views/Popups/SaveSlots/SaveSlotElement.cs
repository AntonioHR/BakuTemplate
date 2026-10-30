using System;
using PointNSheep.BakuEngine.Core.Persistence.Data.HeaderData;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.UI.ItemPanel;
using PointNSheep.BakuEngine.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using Zenject;

namespace PointNSheep.BakuEngine.Views
{
	public class SaveSlotElement : MonoBehaviour, IPanelElement<ISaveSlotInfo>
	{
		[Inject] private SignalBus _signalBus;
		[SerializeReference] public IToggle[] isEmptyToggles;

		public SaveSlotProfileIcon icon;
		public Button buttonStart;
		public Button buttonCreate;
		public Button buttonDelete;
		public TextMeshProUGUI slotNameLabel;
		public TextMeshProUGUI gameTimeLabel;
		public LocalizedString slotIndexText;
		public ISaveSlotInfo SaveSlotInfo { get; private set; }

		public event Action Refreshed;

		private void Awake()
		{
			buttonStart.onClick.AddListener(ClickedStart);
			buttonCreate.onClick.AddListener(ClickedCreate);
			buttonDelete.onClick.AddListener(ClickedDelete);
		}

		private void ClickedDelete()
		{
			_signalBus.Fire(new SaveSlotDeleteRequestSignal(SaveSlotInfo));
		}

		private void ClickedCreate()
		{
			_signalBus.Fire(new SaveSlotSelectedSignal(SaveSlotInfo));
		}

		private void ClickedStart()
		{
			_signalBus.Fire(new SaveSlotSelectedSignal(SaveSlotInfo));
		}

		public void Refresh(ISaveSlotInfo saveSlot)
		{
			SaveSlotInfo = saveSlot;
			if (slotNameLabel != null)
			{
				slotNameLabel.text = slotIndexText.GetLocalizedString(SaveSlotInfo.Index + 1);
			}

			if (gameTimeLabel != null)
			{
				var gameTime = SaveSlotInfo.GetHeaderInfoModule<GameTimeInfoModule>();
				gameTimeLabel.text = gameTime != null ? gameTime?.GameTime.ToString("hh:mm:ss") : "--:--";
			}

			if (icon != null)
			{
				icon.Refresh(saveSlot);
			}

			foreach (var toggle in isEmptyToggles) toggle.SetOn(SaveSlotInfo.IsEmptySlot);
			Refreshed?.Invoke();
		}
	}
}