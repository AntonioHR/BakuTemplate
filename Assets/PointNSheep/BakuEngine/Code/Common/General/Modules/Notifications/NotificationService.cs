using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Core;
using PointNSheep.BakuEngine.GameStructure.Chapters.SaveData;
using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.BakuEngine.Notifications
{
	[SessionService]
	public class NotificationService : PersistentBakuService<NotificationSaveData, NotificationConfigs>
	{
		private Dictionary<NotificationTrackAsset, NotificationTrack> _tracks = new Dictionary<NotificationTrackAsset, NotificationTrack>();

		#region Initialization and Save
		public NotificationService(PersistentModuleParameters<NotificationSaveData> saveParams, NotificationConfigs configs) : base(saveParams, configs)
		{
		}

		[Inject]
		private void Init()
		{
			_tracks = Configs.trackDatabase.BuildInstancesFromSave(Save.trackStates,
				(state, asset) => new NotificationTrack (state, asset));
		}
		public override NotificationSaveData GenerateSaveData()
		{  
			return new NotificationSaveData()
			{
				trackStates = _tracks.ToDictionary(kvp => kvp.Key.Id, kvp => kvp.Value.State)
			};
		}
		#endregion
		

		public NotificationTrack GetTrack(NotificationTrackAsset track)
		{
			return _tracks.GetOrAdd(track, () => new NotificationTrack(new NotificationTrackState(), track));
		}
	}
}