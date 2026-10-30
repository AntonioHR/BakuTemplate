using System;
using JetBrains.Annotations;
using PointNSheep.BakuEngine.Core.Persistence;
using PointNSheep.BakuEngine.Core.Preferences;
using PointNSheep.BakuEngine.GameStructure.GameSessions;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.UI;
using PointNSheep.BakuEngine.UI.MVC;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Views.MainMenu
{
	[UsedImplicitly]
	public class MainMenuController : IViewController<MainMenuView>, IDisposable
	{
		private readonly PopupSpawnService _popupSpawnService;
		private readonly ISessionLifecycleService _sessionService;
		private readonly ISaveSlotContentLoader _saveSlotContentLoader;
		private readonly MainMenuView _view;
		private readonly DiContainer _container;

		public MainMenuController(MainMenuView view, PopupSpawnService popupSpawnService, ISessionLifecycleService sessionService, ISaveSlotContentLoader saveSlotContentLoader, SignalBus signalBus, DiContainer container)
		{
			_view = view;
			_popupSpawnService = popupSpawnService;
			_sessionService = sessionService;
			_saveSlotContentLoader = saveSlotContentLoader;
			_container = container;
			Debug.Log("MainMenuController Created");
		}
		
		[Inject]
		public void Setup()
		{
			Debug.Log("MainMenuController initialized");
			
			if(_view.playDesktopButton != null)
				_view.playDesktopButton.onClick.AddListener(OnPlayDesktopClicked);
			if(_view.settingsButton != null)
				_view.settingsButton.onClick.AddListener(OnSettingsClicked);
			if(_view.exitDesktopButton != null)
				_view.exitDesktopButton.onClick.AddListener(OnExitDesktopClicked);
		}
		public void Dispose()
		{
			if(_view.playDesktopButton != null)
				_view.playDesktopButton.onClick.RemoveListener(OnPlayDesktopClicked);
			if(_view.settingsButton != null)
				_view.settingsButton.onClick.RemoveListener(OnSettingsClicked);
			if(_view.exitDesktopButton != null)
				_view.exitDesktopButton.onClick.RemoveListener(OnExitDesktopClicked);
		}

		private void OnExitDesktopClicked()
		{
			var confirmation = _popupSpawnService.SpawnPopupView<GenericConfirmationPopupViewController,  GenericConfirmationPopupView>(_container);
			confirmation.Show(_view.exitConfirmation, (result) =>
			{
				if (result)
				{
					Application.Quit();
				}
			});
		}
		private void OnPlayDesktopClicked()
		{
			RunSlotSelect().FireAndForget();
		}

		private void OnSettingsClicked()
		{
			_popupSpawnService.SpawnSimplePopupView<SimplePreferencesPopup>(_container);
		}


		private async Awaitable RunSlotSelect()
		{
			var popup = _popupSpawnService.SpawnPopupView<SaveSlotPopupViewController, SaveSlotPopupView>(_container);

			var result = await popup.SelectSaveSlot();

			if (result != null)
			{
				_view.DisableInput();
				await _sessionService.BeginGameSession(new GameSessionParameters(result, _saveSlotContentLoader.LoadSlotContent(result.Index).modules, result.IsEmptySlot));
			}
		}
	}
}