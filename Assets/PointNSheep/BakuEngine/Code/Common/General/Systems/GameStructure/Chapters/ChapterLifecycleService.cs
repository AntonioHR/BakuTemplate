using System;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.GameStructure.GameSessions;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Events;
using PointNSheep.BakuEngine.SceneLoading;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	// [SessionService]
	public class ChapterLifecycleService : BakuService<ChapterFlowConfigs>, IChapterFlowManager
	{
		private readonly ISceneLoader _sceneLoader;
		private readonly SignalBus _signalBus;
		private readonly IChapterTransitionsPresenter _chapterTransitionsPresenter;
		private readonly SessionFlowManager _sessionFlowManager;

		public IChapterDefinition ActiveChapterDefinition { get; private set; }
		
		public ChapterLifecycleService(
			ChapterFlowConfigs configs, 
			ISceneLoader sceneLoader, ISessionLifecycleService sessionService, SignalBus signalBus,
			[InjectOptional(Id = RunFromIds.ActiveChapter)] IChapterDefinition activeChapterDefinition, IChapterTransitionsPresenter chapterTransitionsPresenter, SessionFlowManager sessionFlowManager) :
			base(configs)
		{
			this._sceneLoader = sceneLoader;
			_signalBus = signalBus;
			ActiveChapterDefinition = activeChapterDefinition;
			_chapterTransitionsPresenter = chapterTransitionsPresenter;
			_sessionFlowManager = sessionFlowManager;
		}
		
		public async Awaitable StartChapter(ChapterStartParams parameters)
		{
			ActiveChapterDefinition = parameters.ChapterDefinition;
			
			_signalBus.Fire(new ChapterStartRequestedEvent(parameters));
			
			if (parameters.IsReset)
				await _chapterTransitionsPresenter.PresentChapterResetComplete();
			else
				await _chapterTransitionsPresenter.PresentEnterChapter();
			
			await _sceneLoader.LoadExtraScene(Configs.chapterContextScene);
			// await _sceneLoader.UnloadCurrentMainScene(); //No need to unload this as it will be switched out of

			Debug.Log("Firing Chapter Started Event");
			_signalBus.Fire(new ChapterStartedEvent(parameters));
		}
		public async Awaitable ExitChapter(ChapterExitParameters parameters)
		{
			await _chapterTransitionsPresenter.PresentExitChapter();
			await _sessionFlowManager.ReturnToSessionRoot();
			await _sceneLoader.UnloadExtraScene(Configs.chapterContextScene);
			await _chapterTransitionsPresenter.PresentEnterChapterSelect();
		}
		public async Awaitable RestartChapter()
		{
			var chapterParams = new ChapterStartParams(ActiveChapterDefinition, isReset: true);
			await _chapterTransitionsPresenter.PresentChapterResetStart();
			await _sceneLoader.UnloadExtraScene(Configs.chapterContextScene);
			await StartChapter(chapterParams);
		}
	}
}