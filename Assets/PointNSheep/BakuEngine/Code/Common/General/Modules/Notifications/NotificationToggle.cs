using PointNSheep.BakuEngine.ComponentToggles;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Notifications
{
	public class NotificationToggle : MonoBehaviour
	{
		public BlockGate SilencerGate => _activation.BlockGate;
		
		public NotificationTrackAsset track;
		[InjectOptional]
		private NotificationService _service;

		[SerializeReference]
		public IToggle[] toggles;

		private NotificationTrack _notificationTrack;
		private readonly GatedBool _activation = new GatedBool();


		private void Start()
		{
			Debug.Assert(_service != null || track == null, "NotificationService is not injected.");
			if (_service == null || track == null)
			{
				SetToggles(false);
				enabled = false;
				return;
			}
			_notificationTrack = _service.GetTrack(track);
			_notificationTrack.OnStateChanged += OnStateChanged;
			SilencerGate.AddBinding(OnSilencedChanged);
			Refresh();
		}


		private void OnDestroy()
		{
			if(_notificationTrack!= null)
				_notificationTrack.OnStateChanged -= OnStateChanged;
		}

		private void OnStateChanged(NotificationTrack obj)
		{
			Refresh();
		}
		private void OnSilencedChanged(bool obj)
		{
			Refresh();
		}

		private void Refresh()
		{
			_activation.BaseValue = _notificationTrack.HasNotification;
			SetToggles(_activation.Value);
		}

		private void SetToggles(bool value)
		{
			toggles.SetAllTo(value);			
		}

	}
}