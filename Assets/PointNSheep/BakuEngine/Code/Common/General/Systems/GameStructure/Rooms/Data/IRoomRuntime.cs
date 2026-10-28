using System;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.Data
{
	public interface IRoomRuntime
	{
		event Action RoomStarted;
		event Action ReachedExit; 
		event Action<RoomConcludeParams> RoomConcluded;
		RoomResult? Result { get; }
		bool HasResult => Result.HasValue;
		bool IsRespawn { get; }

		void Begin();
		event Action<RoomResult> RoomResultRegistered;
	}
}