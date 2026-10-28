using System;
using System.Collections.Generic;
using System.Linq;
using Eflatun.SceneReference;
using PointNSheep.BakuEngine.Collectibles;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Localization;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	[Serializable]
	public class BasicRoomTrialChapterDefinition : IChapterDefinition, ISource<ILinearWorld>
	{
		[SerializeField] private string id;
		[HideLabel]
		[InlineProperty]
		[SerializeField] private BasicHeaderInfo headerInfo;
		[HideLabel]
		[InlineProperty]
		[SerializeField] private BasicWorld world;


		public BasicWorld World => world;
		public CollectibleSetAsset CollectibleSetAsset => null;
		public IChapterHeaderInfo HeaderInfo => headerInfo;
		public IRoomDefinition StartingRoom => world.Rooms.FirstOrDefault();
		public int RoomCount => world.Rooms.Count;
		public string Id => id;
		public IRoomDefinition GetRoom(int index)
		{
			return world.Rooms[index];
		}

		public int? GetRoomIndex(RoomId roomId)
		{
			return world.Rooms.FindIndex((r=> r.RoomId == roomId));
		}

		public IReadOnlyList<IDetourRoomDefinition> DetourRooms => World.DetourRooms;
		public IReadOnlyList<IRoomDefinition> Rooms => world.Rooms;


		[Serializable]
		public class BasicWorld : ILinearWorld
		{

			[TableList]
			[SerializeField] private List<Room> rooms;
			[TableList]
			[SerializeField] private List<Room> detourRooms;
			[SerializeField] private List<DetourRoom> detours;
			public IReadOnlyList<IRoomDefinition> Rooms => rooms;

			public IReadOnlyList<IDetourRoomDefinition> DetourRooms => detours;
		}

		[Serializable]
		public class Room : IRoomDefinition
		{
			[HideLabel]
			[InlineProperty]
			[SerializeField] private RoomId roomId;
			[SerializeField] private LocalizedString title;
			[SerializeField] private Sprite previewSprite;
			[Scene]
			[SerializeField] private SceneReference scene;


			public LocalizedString Title => title;
			public Sprite PreviewSprite => previewSprite;
			public RoomId RoomId => roomId;
			public virtual bool IsDetour => false;
			public string CollectibleId => null;
			public SceneReference RoomScene => scene;
		}
		[Serializable]
		public class DetourRoom : Room, IDetourRoomDefinition
		{
			[SerializeField] private RoomId detourReturn;
			public RoomId DetourReturn => detourReturn;
			public override bool IsDetour => true;
		}
		[Serializable]
		public class BasicHeaderInfo : IChapterHeaderInfo
		{
			[SerializeField] private LocalizedString title;
			[SerializeField] private Sprite icon;
			[SerializeField] private Color color = Color.white;

			public LocalizedString Title => title;

			public Sprite Icon => icon;

			public Color Color => color;
		}

		ILinearWorld ISource<ILinearWorld>.GetTarget() => world;
	}
}