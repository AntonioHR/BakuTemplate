using System;
using PointNSheep.BakuEngine.Core.Persistence;
using PointNSheep.BakuEngine.GameStructure.Data;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure
{
	public class SaveProgressEveryRoom : IDisposable
	{
		private readonly GameSaver _gameSaver;
		private readonly IWorldNavigator _worldNavigator;

		public SaveProgressEveryRoom(GameSaver gameSaver, IWorldNavigator worldNavigator)
		{
			_gameSaver = gameSaver;
			_worldNavigator = worldNavigator;
		}

		[Inject]
		private void Init()
		{
			_worldNavigator.RoomLoaded += OnRoomLoaded;
		}

		public void Dispose()
		{
			_worldNavigator.RoomLoaded -= OnRoomLoaded;
		}

		private void OnRoomLoaded(IRoomDefinition obj)
		{
			_gameSaver.SaveGame();
		}
	}
}