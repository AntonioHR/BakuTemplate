using System;
using System.Collections.Generic;
using PointNSheep.BakuEngine.GameStructure.Data;

namespace PointNSheep.BakuEngine.Collectibles
{
	public class RoomPickupHandler : IDisposable
	{
		public Action<CollectiblePickup> PickedUpCollectible;
		public Action<CollectiblePickup, ShardProgress> PickedUpShard;
		private readonly PickupCommitStrategy _strategy;
		private readonly IRoomRuntime _room;
		private readonly CollectibleService _service;
		private readonly List<CollectiblePickup> _toCommit = new List<CollectiblePickup>();

		public RoomPickupHandler(IRoomRuntime room, CollectibleService service, PickupCommitStrategy strategy)
		{
			_room = room;
			_service = service;
			_strategy = strategy;
			_room.ReachedExit += OnRoomComplete;
		}
		public void Dispose()
		{
			_room.ReachedExit -= OnRoomComplete;
		}

		private void OnRoomComplete()
		{
			if (_strategy == PickupCommitStrategy.OnRoomComplete)
			{
				foreach (var c in _toCommit)
				{
					Commit(c);
				}
			}
		}

		public void OnPickedUp(CollectiblePickup pickup)
		{
			if (_strategy == PickupCommitStrategy.OnPickup)
			{
				Commit(pickup);
			}
			else
			{
				_toCommit.Add(pickup);
			}
			PickedUpCollectible?.Invoke(pickup);
		}

		private void Commit(CollectiblePickup pickup)
		{
			_service.GetSetFor(pickup.SetAsset).Collect(pickup.itemId);
		}

		public void OnShardProgress(CollectiblePickup pickup, ShardProgress progress)
		{
			PickedUpShard?.Invoke(pickup, progress);
		}
	}
}