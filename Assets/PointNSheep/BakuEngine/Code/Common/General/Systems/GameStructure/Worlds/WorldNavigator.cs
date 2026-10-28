using System;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Data;
using PointNSheep.BakuEngine.SceneLoading;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.GameStructure
{
	//Chapter Context
	public class WorldNavigator : IWorldNavigator
	{
		public event Action<IRoomDefinition> RoomChanged;
		public event Action<IRoomDefinition> RoomLoaded;
		
		private readonly ISceneLoader _sceneLoader;

		public WorldNavigator(ISceneLoader sceneLoader)
		{
			_sceneLoader = sceneLoader;
		}

		[InjectOptional(Id = RunFromIds.CurrentRoom)]
		public IRoomDefinition CurrentRoomDefinition { get; private set; }

		public async Awaitable GoToRoom(IRoomDefinition roomDefinition)
		{
			await LoadRoom(roomDefinition);
		}

		public async Awaitable ReloadCurrentRoom()
		{
			Debug.Assert(CurrentRoomDefinition != null);
			await LoadRoom(CurrentRoomDefinition);
		}


		private async Awaitable LoadRoom(IRoomDefinition roomDefinition)
		{
			Debug.Log($"Going to room: {roomDefinition.RoomId}");
			bool changed = CurrentRoomDefinition != roomDefinition;
			CurrentRoomDefinition = roomDefinition;
			await _sceneLoader.LoadMainScene(roomDefinition.RoomScene.Path);
			if(changed)
				RoomChanged?.Invoke(CurrentRoomDefinition);
			RoomLoaded?.Invoke(roomDefinition);
		}
	}

}