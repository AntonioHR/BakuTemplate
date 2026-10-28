using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.GameStructure.Chapters
{
	public class RoomData
	{
		public bool IsDetour => DisplayIndex == null;
		public int? DisplayIndex { get; }
		public readonly IRoomDefinition RoomDef;

		public RoomData(IRoomDefinition roomDef, int? index, bool visited, bool completed, bool? collectibleState, RoomData detourReturn = null)
		{
			RoomDef = roomDef;
			DisplayIndex = index;
			IsVisited = visited;
			IsCompleted = completed;
			CollectibleState = collectibleState;
			DetourReturn = detourReturn;
		}

		public bool IsCompleted { get; }
		public bool IsVisited { get; }
		public bool IsLocked => !IsVisited;
		public bool? CollectibleState { get; }
		
		public RoomData DetourReturn { get; }
		public string RoomIndexString => DisplayIndex != 0 ? $"{DisplayIndex}." : "";
	}
}