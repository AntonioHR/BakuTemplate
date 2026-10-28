using System;
using PointNSheep.BakuEngine.Debugging;
using PointNSheep.BakuEngine.GameStructure;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	//Chapter Context
	public class LinearWorldChapterFlow : ILinearWorldChapterFlow, IChapterStartRunner
	{
		public event Action<ChapterStartedEvent> ChapterPrepared;
		public event Action<ChapterStartedEvent> ChapterStarted;
		
		private readonly IWorldNavigator _worldNavigator;
		private readonly ILinearWorld _world;
		private readonly LinearWorldNavigator _navigator;
		private readonly DetourRunner _detourResolver;
		private readonly WorldNavigationState _state;
		private readonly SignalBus _signalBus;
		private readonly IChapterDefinition _chapter;
		private readonly IChapterCompletePresenter _chapterCompletePresenter;

		public IRoomDefinition CurrentRoomDefinition => _world.Rooms[_state.ActiveMainRoomIndex ?? 0];

		public LinearWorldChapterFlow(ILinearWorld world, IWorldNavigator worldNavigator,
			LinearWorldNavigator navigator, DetourRunner detourResolver, WorldNavigationState state, IChapterCompletePresenter chapterCompletePresenter, SignalBus signalBus, IChapterDefinition chapter)
		{
			_world = world;
			_worldNavigator = worldNavigator;
			_navigator = navigator;
			_detourResolver = detourResolver;
			_state = state;
			_chapterCompletePresenter = chapterCompletePresenter;
			_signalBus = signalBus;
			_chapter = chapter;
		}


		public async Awaitable RunChapterStart(ChapterStartedEvent ev)
		{
			var init = new WorldProgressInitialization(ev.Parameters, _navigator, _detourResolver, _world, _state);
			var startingRoom = init.Run();
			ChapterPrepared?.Invoke(ev);
			await _worldNavigator.GoToRoom(startingRoom);
			ChapterStarted?.Invoke(ev);
		}
		public async Awaitable RunFailRetry()
		{
			await _worldNavigator.ReloadCurrentRoom();
		}
		public async Awaitable RunEnterDetour(RoomId target)
		{
			await MoveIntoRoom(_detourResolver.StartDetour(target), RoomChangeMethod.DetourStart);
		}
		public async Awaitable RunDetourCancel()
		{
			await MoveIntoRoom(_detourResolver.CancelDetour(), RoomChangeMethod.DetourCancel);
		}
		public async Awaitable RunCompletedAdvance()
		{
			await ResolveNextStep(_navigator.AdvanceToNextStep());
		}
		public async Awaitable RunForcedChapterEnding()
		{
			await RunChapterComplete();
		}
		
		#region Helpers
		private async Awaitable ResolveNextStep(WorldProgressStep step)
		{
			if (step.Room != null)
			{
				await MoveIntoRoom(step.Room, step.RoomChangeMethod);
			} else if (step.ReachedChapterEnd)
			{
				await RunChapterComplete();
			}
			else
			{
				PnSDebugging.ShowErrorPopup("Reached Dead end, something wrong with chapter setup");
			}
		}

		private async Awaitable RunChapterComplete()
		{
			await _chapterCompletePresenter.PresentChapterComplete();
			_signalBus.Fire(new ChapterCompleteEvent(new ChapterCompleteParams(_chapter)));
		}

		private async Awaitable MoveIntoRoom(IRoomDefinition target, RoomChangeMethod changeMethod)
		{
			_state.LastRoomChangeMethod = changeMethod;
			await _worldNavigator.GoToRoom(target);
		}
		#endregion
	}
}