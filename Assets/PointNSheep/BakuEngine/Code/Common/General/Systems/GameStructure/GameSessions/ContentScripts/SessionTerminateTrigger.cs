using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions.ContentScripts
{
	public class SessionTerminateTrigger : BakuTriggerBase
	{
		[Inject]
		private ISessionLifecycleService _lifecycleService;
		protected override void OnTriggered()
		{
			_lifecycleService.TerminateGameSession().FireAndForget();
		}
	}
}