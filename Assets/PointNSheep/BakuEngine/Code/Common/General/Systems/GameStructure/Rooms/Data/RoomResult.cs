namespace PointNSheep.BakuEngine.GameStructure.Data
{
	public enum RoomResult { Success, Fail, ExitDetour, EnterDetour, ForceChapterComplete }
	
		
	public enum RoomChangeMethod
	{
		NextRoom,
		DetourStart,
		DetourCancel,
		DetourComplete
	}
}