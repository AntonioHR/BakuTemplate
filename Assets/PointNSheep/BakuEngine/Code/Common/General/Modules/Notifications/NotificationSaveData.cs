using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.Core;

namespace PointNSheep.BakuEngine.Notifications
{
	[Serializable]
	public class NotificationSaveData : IModuleSaveData
	{
		public Dictionary<string, NotificationTrackState> trackStates = new Dictionary<string, NotificationTrackState>();
	}
}