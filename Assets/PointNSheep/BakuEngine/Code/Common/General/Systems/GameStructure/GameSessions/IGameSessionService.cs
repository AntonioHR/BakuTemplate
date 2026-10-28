using System;
using PointNSheep.BakuEngine.Core.Persistence.Data.SaveSlots;
using PointNSheep.BakuEngine.GameStructure.GameSessions.Data;
using UnityEngine;

namespace PointNSheep.BakuEngine.GameStructure.GameSessions
{
	public interface ISessionLifecycleService
	{
		ISessionParameters CurrentSessionParameters { get; }
		Awaitable BeginGameSession(GameSessionParameters parameters);
		Awaitable TerminateGameSession();
	}
	
	public interface IActiveSaveSlotSource
	{
		public int? ActiveSaveSlotIndex => ActiveSaveSlot?.Index;
		
		public ISaveSlotInfo ActiveSaveSlot { get; }
	}
}