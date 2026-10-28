using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.BakuEngine.Core.Persistence.ContentScripts
{
	public class GameSaveTrigger : BakuTriggerBase
	{
		[Inject]
		private GameSaver _gameSaver;
		
		protected override void OnTriggered()
		{
			_gameSaver.SaveGame();
		}
	}
}