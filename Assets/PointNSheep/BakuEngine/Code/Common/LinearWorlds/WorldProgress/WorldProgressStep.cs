using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class WorldProgressStep
	{
		public bool ReachedChapterEnd { get; }
		public IRoomDefinition Room;
		public readonly RoomChangeMethod RoomChangeMethod;

		private WorldProgressStep(IRoomDefinition room, RoomChangeMethod roomChangeMethod, bool reachedChapterEnd = false)
		{
			Room = room;
			RoomChangeMethod = roomChangeMethod;
			ReachedChapterEnd = reachedChapterEnd;
		}

		private WorldProgressStep(bool reachedChapterEnd = false)
		{
			ReachedChapterEnd = reachedChapterEnd;
		}

		public static WorldProgressStep ChapterComplete()
		{
			return new WorldProgressStep(reachedChapterEnd: true);
		}

		public static WorldProgressStep NoProgress()
		{
			return new WorldProgressStep();
		}
		public static WorldProgressStep ToRoom(IRoomDefinition room, RoomChangeMethod roomChangeMethod)
		{
			return new WorldProgressStep(room, roomChangeMethod);
		}
	}
}