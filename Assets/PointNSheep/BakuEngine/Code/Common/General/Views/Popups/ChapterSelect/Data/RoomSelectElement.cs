// using System;
// using System.Collections.Generic;
// using PointNSheep.BakuEngine.Collectibles;
// using PointNSheep.BakuEngine.GameStructure.Chapters;
// using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;
// using PointNSheep.BakuEngine.GameStructure.Data;
// using PointNSheep.BakuEngine.Utils;
// using UnityEngine;
//
// namespace PointNSheep.BakuEngine.Views.ChapterSelect
// {
// 	public class RoomSelectElement
// 	{
// 		private IChapterDefinition _chapterDefinition;
// 		private IRoomDefinition _roomDefinition;
// 		private ChapterSaveData _chapterSaveData;
// 		private ICollectibleSet _collectibles;
// 		private readonly int _indexInUI;
//
// 		public RoomSelectElement(IRoomDefinition roomDefinition, IChapterDefinition chapterDefinition,
// 			ChapterSaveData chapterSaveData, ICollectibleSet collectibles, int indexInUI = -1)
// 		{
// 			_indexInUI = indexInUI; 
// 			_chapterDefinition = chapterDefinition;
// 			_chapterSaveData = chapterSaveData;
// 			_collectibles = collectibles;
// 			_roomDefinition = roomDefinition;
// 			Unlocked = CalculateUnlocked();
// 			CollectibleState = CalculateCollectibleState();
// 		}
//
// 		private bool? CalculateCollectibleState()
// 		{
// 			string collectibleId = _roomDefinition.CollectibleId;
// 			if (string.IsNullOrEmpty(collectibleId) || _collectibles == null)
// 				return null;
//
// 			return _collectibles.IsCollected(collectibleId);
// 		}
//
// 		public IRoomDefinition RoomDefinition => _roomDefinition;
// 		public IChapterDefinition ChapterDefinition => _chapterDefinition;
// 		public ChapterSaveData ChapterSaveData => _chapterSaveData;
//
// 		public bool Unlocked { get; }
// 		public string RoomIndexString => _indexInUI.ToString();
// 		public string RoomTitle => _roomDefinition.Title.GetLocalizedString();
// 		public bool IsFirstRoom => _indexInUI == 0;
// 		
// 		public bool? CollectibleState { get; private set; }
// 		public bool Completed { get; }
//
//
// 		private bool CalculateUnlocked()
// 		{
// 			var progressData = _chapterSaveData.GetOrCreateModule<LinearWorldProgressSaveDataModule>();
// 			
// 			if (_roomDefinition.IsDetour)
// 			{
// 				if (progressData == null)
// 					return false;
// 				else
// 				{
// 					return progressData.visitedDetours.Contains(_roomDefinition.RoomId);
// 				}
// 			}
// 			else
// 			{
// 				int? indexInChapter = _chapterDefinition.Rooms.FindIndex(r => r.RoomId == _roomDefinition.RoomId);
// 				Debug.Assert(indexInChapter != null, "Room not found in chapter!");
// 				
// 				if (progressData == null)
// 					return indexInChapter == 0;
// 				else
// 					return progressData.maxVisitedRoom >= indexInChapter;
// 			}
// 		}
// 	}
// }