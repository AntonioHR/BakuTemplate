using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.GameStructure.Chapters;
using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;
using PointNSheep.BakuEngine.GameStructure.Data;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class LinearWorldProgressRegistrationSystem : ChapterSystem<LinearWorldProgressSaveDataModule>, IDisposable
	{
		private readonly LinearWorldNavigator _navigator;
		private readonly DetourRunner _detourRunner;
		private readonly WorldNavigationState _worldState;

		private int _maxVisitedRoom;
		private int _maxCompletedRoom;
		private HashSet<string> _visitedDetours;

		public LinearWorldProgressRegistrationSystem(LinearWorldNavigator navigator, WorldNavigationState worldState, DetourRunner detourRunner)
		{
			_navigator = navigator;
			_worldState = worldState;
			_detourRunner = detourRunner;
		}

		[Inject]
		private void Init()
		{
			_navigator.AdvancedToNextRoom += OnRoomAdvance;
			_navigator.ReceivedRoomResult += OnRoomResult;
			_detourRunner.DetourStarted += OnDetourStarted;
		}


		public void Dispose()
		{
			_navigator.AdvancedToNextRoom -= OnRoomAdvance;
			_detourRunner.DetourStarted -= OnDetourStarted;
		}
		
		
		protected override void Initialize(LinearWorldProgressSaveDataModule saveData)
		{
			_maxVisitedRoom = saveData.maxVisitedRoom;
			_visitedDetours = new HashSet<string>(saveData.visitedDetours);
		}

		protected override void ApplySaveData(LinearWorldProgressSaveDataModule saveDataModule)
		{
			saveDataModule.maxVisitedRoom = _maxVisitedRoom;
			saveDataModule.maxCompletedRoom = _maxCompletedRoom;
			saveDataModule.visitedDetours = new List<string>(_visitedDetours);
			saveDataModule.completedDetours = CalculateCompletedDetours(saveDataModule);
		}

		private List<string> CalculateCompletedDetours(LinearWorldProgressSaveDataModule saveDataModule)
		{
			var detours = new HashSet<string>(saveDataModule.visitedDetours);
			foreach (var d in _worldState.CompletedDetours)
			{
				detours.Add(d);
			}

			var det = detours.ToList();
			return det;
		}

		private void OnRoomAdvance()
		{
			if(!_worldState.ActiveMainRoomIndex.HasValue)
				return;
			int room = _worldState.ActiveMainRoomIndex.Value;

			_maxVisitedRoom = Mathf.Max(_maxVisitedRoom, room);
		}
		private void OnRoomResult(RoomResult obj)
		{
			if(!_worldState.ActiveMainRoomIndex.HasValue)
				return;
			int room = _worldState.ActiveMainRoomIndex.Value;
			
			_maxCompletedRoom = Mathf.Max(_maxCompletedRoom, room);
		}

		private void OnDetourStarted(IDetourRoomDefinition detourRoomDefinition)
		{
			Debug.Assert(detourRoomDefinition != null);
			_visitedDetours.Add(detourRoomDefinition.RoomId);
		}
	}
}