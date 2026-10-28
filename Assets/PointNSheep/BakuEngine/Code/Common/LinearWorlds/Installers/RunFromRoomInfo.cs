using System;
using System.Linq;
using PointNSheep.BakuEngine.Core.Initialization;
using PointNSheep.BakuEngine.GameStructure.Data;
using TriInspector;

namespace PointNSheep.BakuEngine.LinearWorlds
{
	public class RunFromRoomInfo : RunFromSceneInfo<RunFromRoomInfo.Data>
	{
		public ChapterAssetBase Chapter => data.asset;
		[Serializable]
		public class Data : RunFromSceneInfoData
		{
			public ChapterAssetBase asset;

			public IRoomDefinition FindRoom()
			{
				return asset.ChapterDefinition.GetRoomBySceneName(RunScene);
			}
		}

	}
	
}