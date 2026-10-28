using System;
using System.Threading.Tasks;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	//Session Context
	public class LinearWorldSessionFlow: IDisposable
	{
		private readonly SignalBus _signalBus;
		private readonly IChapterFlowManager _chapterFlowManager;

		public LinearWorldSessionFlow(SignalBus signalBus, IChapterFlowManager chapterFlowManager)
		{
			_signalBus = signalBus;
			_chapterFlowManager = chapterFlowManager;
		}

		[Inject]
		private void Initialize()
		{
			_signalBus.Subscribe<ChapterCompleteEvent>(OnChapterComplete);
			_signalBus.Subscribe<ChapterDeadEndEvent>(OnChapterDeadEnd);
		}

		public void Dispose()
		{
			_signalBus.Unsubscribe<ChapterCompleteEvent>(OnChapterComplete);
			_signalBus.Unsubscribe<ChapterDeadEndEvent>(OnChapterDeadEnd);
		}

		private void OnChapterDeadEnd(ChapterDeadEndEvent obj)
		{
			_chapterFlowManager.ExitChapter(new ChapterExitParameters(ChapterExitParameters.ExitMeans.DeadEnd)).FireAndForget();
		}

		private void OnChapterComplete(ChapterCompleteEvent obj)
		{
			RunChapterCompleteFlow(obj.Parameters).FireAndForget(nameof(RunChapterCompleteFlow));
		}

		private async Task RunChapterCompleteFlow(ChapterCompleteParams parameters)
		{
			Debug.Log($"Showed chapter complete, now returning to chapter select");
			await _chapterFlowManager.ExitChapter(new ChapterExitParameters(ChapterExitParameters.ExitMeans.Complete));
		}
	}
}