using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.CoreScenes;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Events;
using PointNSheep.BakuEngine.SceneLoading;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions
{
	[ProjectService]
	public class SessionLifecycleService : BakuService, ISessionLifecycleService, IActiveSaveSlotSource
	{
		private GameSessionParameters _currentSessionParams;
		private readonly CoreScenesService _coreScenesService;
		private readonly ISceneLoader _sceneLoader;
		private readonly SignalBus _signalBus;

		public ISessionParameters CurrentSessionParameters => _currentSessionParams;

		public ISaveSlotInfo ActiveSaveSlot => _currentSessionParams.SaveInfo;

		public SessionLifecycleService(ISceneLoader sceneLoader, SignalBus signalBus, 
			[InjectOptional(Id = RunFromIds.SessionStartParams)]GameSessionParameters currentSessionParams, CoreScenesService coreScenesService)
		{
			_sceneLoader = sceneLoader;
			_signalBus = signalBus;
			PnSDebugging.Log($"ActiveSessionParams == null? {currentSessionParams == null}", category:nameof(SessionLifecycleService));
			_currentSessionParams = currentSessionParams;
			_coreScenesService = coreScenesService;
		}

		public async Awaitable BeginGameSession(GameSessionParameters parameters)
		{
			_currentSessionParams = parameters;
			//Initializing the Game Context should create the WorldNavigator that starts up the current session 
			Debug.Log("Starting Game Context");
			await _coreScenesService.LoadSessionContext();
			await _sceneLoader.UnloadCurrentMainScene();

			Debug.Log("Firing Session Started Event");
			_signalBus.Fire(new SessionStartedEvent(parameters));
		}

		public async Awaitable TerminateGameSession()
		{
			_currentSessionParams = null;
			await _coreScenesService.UnloadSessionContext();
			await _coreScenesService.LoadMainMenu();
		}

	}
}