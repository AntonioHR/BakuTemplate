namespace PointNSheep.BakuEngine.GameStructure.Data
{
	public class RoomConcludeParams
	{
		public readonly RoomResult Result;
		public RoomId? DetourTarget;

		public RoomConcludeParams(RoomResult result, RoomId? detourTarget = null)
		{
			Result = result;
			DetourTarget = detourTarget;
		}
	}
}