using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions.Events {
	public class SessionStartedEvent
	{
		public GameSessionParameters Parameters { get; }
		public SessionStartedEvent(GameSessionParameters parameters)
		{
			Parameters = parameters;
		}
	}
}