using System;
using PointNSheep.BakuEngine.Utils;
using Zenject;

namespace PointNSheep.BakuEngine.Notifications
{
	public class NotificationActionTrigger : BakuTriggerBase
	{
		public enum Action { Consume, Add }

		public Action action;
		public NotificationTrackAsset track;

		private NotificationTrack _notificationTrack;


		[Inject]
		private void Init(NotificationService service)
		{
			_notificationTrack = service.GetTrack(track);
		}
		
		protected override void OnTriggered()
		{
			switch (action)
			{
				case Action.Consume:
					TryConsume();
					break;
				case Action.Add:
					TryTrigger();
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		private void TryTrigger()
		{
			if(!_notificationTrack.HasNotification)
				_notificationTrack.AddNotification();
		}

		private void TryConsume()
		{
			if(_notificationTrack.HasNotification)
				_notificationTrack.Consume();
		}
	}
}