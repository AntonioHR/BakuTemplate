using System;
using System.Diagnostics;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.LinearWorlds;

namespace PointNSheep.BakuEngine.GameStructure
{
	public class RoomFlowNotifier : IDisposable
	{
		private readonly IRoomRuntime _room;
		private readonly IRoomResultRegistrator _resultRegistrator;
		private readonly ILinearWorldChapterFlow _chapterFlow;

		public RoomFlowNotifier(IRoomRuntime room, ILinearWorldChapterFlow chapterFlow, IRoomResultRegistrator resultRegistrator)
		{
			_room = room;
			_chapterFlow = chapterFlow;
			_resultRegistrator = resultRegistrator;
			_room.RoomConcluded += OnRoomConcluded;
		}
		public void Dispose()
		{
			_room.RoomConcluded -= OnRoomConcluded;
		}
		private void OnRoomConcluded(RoomConcludeParams obj)
		{
			_resultRegistrator.RegisterRoomResult(obj.Result);
			switch (obj.Result)
			{
				case RoomResult.ForceChapterComplete:
					_chapterFlow.RunForcedChapterEnding().FireAndForget();
					break;
				case RoomResult.Success:
					_chapterFlow.RunCompletedAdvance().FireAndForget();
					break;
				case RoomResult.Fail:
					_chapterFlow.RunFailRetry().FireAndForget();
					break;
				case RoomResult.EnterDetour:
					Debug.Assert(obj.DetourTarget != null, "obj.DetourTarget != null");
					_chapterFlow.RunEnterDetour(obj.DetourTarget.Value).FireAndForget();
					break;
				case RoomResult.ExitDetour:
					_chapterFlow.RunDetourCancel().FireAndForget();
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

	}
}