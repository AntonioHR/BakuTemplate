using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.IdTriggers;
using TriInspector;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.Collectibles
{
	[RequireComponent(typeof(CollectiblePickup))]
	public class CollectibleShardRequirement : MonoBehaviour
	{
		[Required]
		public CollectiblePickup pickup;

		[Inject]
		private RoomPickupHandler _pickupHandler;

		public bool autoCollect = true;

		private readonly List<CollectibleShard> _shards = new List<CollectibleShard>();
		private int _required;
		private int _collected;
		private IdTriggerContext _idTriggerContext;
		public int CollectedCount => _collected;


		private void Start()
		{
			_idTriggerContext = GetComponent<IdTriggerContext>();
			gameObject.SetActive(false);
		}

		private void OnDestroy()
		{
			foreach (var s in _shards)
			{
				s.Collected -= OnShardCollected;
			}
		}

		public void Register(CollectibleShard shard)
		{
			_required++;
			_shards.Add(shard);
		}

		public void OnShardCollected()
		{
			_collected++;
			_pickupHandler.OnShardProgress(pickup, new ShardProgress()
			{
				Collected = _collected,
				Required = _required
			});
			
			if (_collected >= _required)
			{
				if (autoCollect)
				{
					pickup.CollectNoTouch();
				}
				else
				{
					gameObject.SetActive(true);
					_idTriggerContext.FireTrigger("shards-collected");
				}
			}
		}
	}

	public class ShardProgress
	{
		public int Collected;
		public int Required;
	}
}