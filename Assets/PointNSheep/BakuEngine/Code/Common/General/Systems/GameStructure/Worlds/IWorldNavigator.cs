using System;
using System.Threading.Tasks;
using PointNSheep.BakuEngine.GameStructure.Data;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure
{
	public interface IWorldNavigator
	{
		public event Action<IRoomDefinition> RoomChanged;
		public event Action<IRoomDefinition> RoomLoaded;
		IRoomDefinition CurrentRoomDefinition { get; }
		Awaitable GoToRoom(IRoomDefinition roomDefinition);
		Awaitable ReloadCurrentRoom();
	}

}