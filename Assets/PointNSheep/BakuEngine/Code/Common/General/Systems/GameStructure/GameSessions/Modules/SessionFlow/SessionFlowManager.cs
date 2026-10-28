using System;
using PointNSheep.BakuEngine.GameStructure.CoreScenes;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Events;
using PointNSheep.BakuEngine.SceneLoading;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions
{
	public class SessionFlowManager: IDisposable
	{
		
		private readonly ISceneLoader _sceneLoader;
		private readonly SignalBus _signalBus;
		private CoreScenesService _coreScenesService;

		public SessionFlowManager(ISceneLoader sceneLoader, SignalBus signalBus, CoreScenesService coreScenesService)
		{
			_sceneLoader = sceneLoader;
			_signalBus = signalBus;
			_coreScenesService = coreScenesService;
		}

		public async Awaitable ReturnToSessionRoot()
		{
			await _coreScenesService.LoadSessionRoot();
		}
		#region Lifecycle
		[Inject]
		private void Setup()
		{
			Debug.Log("Chapter Action World Navigator Setup");
			_signalBus.Subscribe<SessionStartedEvent>(OnSessionStarted);
		}

		public void Dispose()
		{
			_signalBus.Unsubscribe<SessionStartedEvent>(OnSessionStarted);
		}
		#endregion
		#region Helper Methods
		private void OnSessionStarted(SessionStartedEvent obj)
		{
			ReturnToSessionRoot().FireAndForget();
		}
		#endregion
	}
}