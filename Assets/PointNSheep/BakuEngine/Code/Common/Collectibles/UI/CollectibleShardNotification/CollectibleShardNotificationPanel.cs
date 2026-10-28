using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

namespace PointNSheep.BakuEngine.Collectibles.UI
{
	public class CollectibleShardNotificationPanel : MonoBehaviour
	{
		public TextMeshProUGUI amountText;
		public UnityEvent onPickup;
		
		[Inject]
		private RoomPickupHandler _pickupHandler;

		private void Start()
		{
			_pickupHandler.PickedUpShard += OnPickedUpShard;
		}

		private void OnDestroy()
		{
			_pickupHandler.PickedUpShard -= OnPickedUpShard;
		}

		private void OnPickedUpShard(CollectiblePickup obj, ShardProgress shardProgress)
		{
			amountText.text = $"{shardProgress.Collected}/{shardProgress.Required}";
			onPickup?.Invoke();
		}
	}
}