using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class ChapterStartTrigger
	{
		private SignalBus _signalBus;
		private IChapterStartRunner _runner;

		public ChapterStartTrigger(SignalBus signalBus, IChapterStartRunner runner)
		{
			_signalBus = signalBus;
			_runner = runner;
		}
		[Inject]
		public void Initialize()
		{
			_signalBus.Subscribe<ChapterStartedEvent>(OnChapterStartedEvent);
		}

		public void Dispose()
		{
			_signalBus.Unsubscribe<ChapterStartedEvent>(OnChapterStartedEvent);
		}

		private void OnChapterStartedEvent(ChapterStartedEvent ev)
		{
			_runner.RunChapterStart(ev).FireAndForget();
		}
	}
}