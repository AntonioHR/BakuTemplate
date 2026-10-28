using Eflatun.SceneReference;
using UnityEngine;
using UnityEngine.Localization;

namespace PointNSheep.BakuEngine.GameStructure.Data
{
	
	public interface IRoomDefinition
	{
		LocalizedString Title { get; }
		Sprite PreviewSprite { get; }
		RoomId RoomId { get; }
		bool IsDetour { get; }
		bool CanBeStartingPoint => true;
		string CollectibleId { get; }
		SceneReference RoomScene { get; }
	}
	
	public interface IDetourRoomDefinition : IRoomDefinition
	{
		RoomId DetourReturn { get; }
	}
}