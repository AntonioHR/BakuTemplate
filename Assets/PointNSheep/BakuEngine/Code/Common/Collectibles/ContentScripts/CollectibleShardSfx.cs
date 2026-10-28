using System;
using FMODUnity;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	public class CollectibleShardSfx : MonoBehaviour
	{
		public enum SoundLocation { Pickup, Camera }
		public SoundLocation location = SoundLocation.Camera;
		public EventReference[] pickupSfxs;
		
		private CollectibleShard _shard;
		private Camera _camera;

		private void Awake()
		{
			_camera = Camera.main;
			_shard = GetComponent<CollectibleShard>();
			_shard.Collected += OnShardPickedUp;
			Debug.Assert(pickupSfxs.Length > 0, "pickupSfxs.Length > 0");
		}

		private void OnShardPickedUp()
		{
			if(!_shard.target.pickup.WasCollected)
				RuntimeManager.PlayOneShot(GetPickupSfx(), GetSoundLocation());
		}

		private EventReference GetPickupSfx()
		{
			int index = _shard.target.CollectedCount - 1;
			index = Mathf.Clamp(index, 0, pickupSfxs.Length - 1);
			return pickupSfxs[index];
		}

		private Vector3 GetSoundLocation()
		{
			switch (location)
			{
				case SoundLocation.Pickup:
					return transform.position;
				case SoundLocation.Camera:
					return _camera.transform.position;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}
	}
}