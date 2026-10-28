using System;
using FMODUnity;
using UnityEngine;

namespace PointNSheep.BakuEngine.Collectibles
{
	public class CollectibleSfx : MonoBehaviour
	{
		public enum SoundLocation { Pickup, Camera }
		public SoundLocation location = SoundLocation.Camera;
		public EventReference pickupSfx;
		
		private CollectiblePickup _pickup;
		private Camera _camera;

		private void Awake()
		{
			_camera = Camera.main;
			_pickup = GetComponent<CollectiblePickup>();
			_pickup.Collected += OnPickup;
		}

		private void OnPickup()
		{
			RuntimeManager.PlayOneShot(pickupSfx, GetSoundLocation());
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