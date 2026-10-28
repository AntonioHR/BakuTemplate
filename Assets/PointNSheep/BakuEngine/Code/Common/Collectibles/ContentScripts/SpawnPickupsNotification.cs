using System;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Collectibles
{
	[RequireComponent(typeof(SimpleSpriteNotificationSpawn))]
	public class SpawnPickupsNotification : MonoBehaviour
	{
		[Required]
		public Sprite sprite;
		
		[Inject]
		private RoomPickupHandler _pickupHandler;
		private SimpleSpriteNotificationSpawn _notificationSpawner;

		private void Awake()
		{
			_notificationSpawner = GetComponent<SimpleSpriteNotificationSpawn>();
		}

		[Inject]
		private void Inject()
		{
			_pickupHandler.PickedUpCollectible += OnObjectPickup;
		}

		private void OnDestroy()
		{
			_pickupHandler.PickedUpCollectible -= OnObjectPickup;
		}

		private void OnObjectPickup(CollectiblePickup obj)
		{
			_notificationSpawner.Show(sprite);
		}
	}
}