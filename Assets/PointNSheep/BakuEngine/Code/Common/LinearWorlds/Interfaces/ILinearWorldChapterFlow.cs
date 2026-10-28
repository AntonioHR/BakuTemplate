using PointNSheep.BakuEngine.GameStructure.Data;
using UnityEngine;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public interface ILinearWorldChapterFlow
	{
		Awaitable RunCompletedAdvance();
		Awaitable RunFailRetry();
		Awaitable RunEnterDetour(RoomId target);
		Awaitable RunDetourCancel();
		Awaitable RunForcedChapterEnding();
	}
}