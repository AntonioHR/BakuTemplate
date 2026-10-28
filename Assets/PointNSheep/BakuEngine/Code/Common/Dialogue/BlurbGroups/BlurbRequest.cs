using PointNSheep.BakuEngine.Utils;

namespace PointNSheep.BakuEngine.Dialogue
{
	public class BlurbRequest
	{
		public BlurbRequest(string id, int priority, bool interrupt, bool insistent)
		{
			ID = id;
			Priority = priority;
			Interrupt = interrupt;
			Insistent = insistent;
			_timestamp = Timer.CreateAndStart();
		}

		public readonly string ID;
		public int Priority;
		public readonly bool Interrupt;
		public readonly bool Insistent;
		public float TimeAlive => _timestamp.ElapsedSeconds;
		private readonly Timer _timestamp;

		public void ResetTime() => _timestamp.Restart();
	}
}