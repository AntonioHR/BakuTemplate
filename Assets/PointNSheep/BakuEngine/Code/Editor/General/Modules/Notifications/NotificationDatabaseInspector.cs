using PointNSheep.BakuEngine.Editor.Guids;
using PointNSheep.BakuEngine.Notifications;
using UnityEditor;

namespace PointNSheep.BakuEngine.Editor.Notifications
{
	
	[CustomEditor(typeof(NotificationTrackDatabase))]
	public class NotificationDatabaseInspector : GuidAssetDatabaseInspector<NotificationTrackDatabase, NotificationTrackAsset>
	{
	}
}