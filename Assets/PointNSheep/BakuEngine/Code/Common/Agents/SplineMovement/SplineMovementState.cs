using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Agents
{
	public class SplineMovementState
	{
		public int? TargetNodeIndex;
		public bool ReturningPingPong;
		public bool IsOnExtremity;
		public Timer WaitTime;
	}
}