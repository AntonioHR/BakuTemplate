using System;

namespace PointNSheep.BakuEngine.Notifications
{
	public class NotificationTrack
	{
		public event Action<NotificationTrack> OnStateChanged;
		private NotificationTrackState _state;
		private NotificationTrackAsset _asset;

		public NotificationTrack(NotificationTrackState state, NotificationTrackAsset asset)
		{
			_state = state;
			_asset = asset;
		}

		public NotificationTrackState State => _state;
		public bool HasNotification => _state.hasNotification;
		public bool WasNotConsumed => _state.hasEverConsumed == false;

		public void Consume()
		{
			_state.hasNotification = false;
			_state.hasEverConsumed = true;

			OnStateChanged?.Invoke(this);
		}
		
		public void AddNotification()
		{
			_state.hasNotification = true;
			OnStateChanged?.Invoke(this);
		}
	}
}