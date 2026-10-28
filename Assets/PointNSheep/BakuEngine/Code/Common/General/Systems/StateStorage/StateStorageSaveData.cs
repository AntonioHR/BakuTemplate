using System;
using PointNSheep.BakuEngine.Blackboards;
using PointNSheep.BakuEngine.Core;

namespace PointNSheep.BakuEngine.StateStorage
{
	[Serializable]
	public class StateStorageSaveData : IModuleSaveData
	{
		public Blackboard blackboard;
	}
}