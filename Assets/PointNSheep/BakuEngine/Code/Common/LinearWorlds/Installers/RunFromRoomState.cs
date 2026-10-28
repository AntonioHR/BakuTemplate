using PointNSheep.BakuEngine.GameStructure.GameSessions.InstallMarkers;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class RunFromRoomState
	{
		private bool _active;

		public RunFromRoomState([InjectOptional]RanFromChapterMarker chapterMarker)
		{
			_active = chapterMarker != null;
		}

		public bool TryConsume()
		{
			if (_active)
			{
				_active = false;
				return true;
			}
			
			return false;
		}
	}
}