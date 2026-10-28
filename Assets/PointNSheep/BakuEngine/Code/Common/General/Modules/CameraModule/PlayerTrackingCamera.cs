using System;
using Unity.Cinemachine;
using UnityEngine;
using Zenject;

namespace PointNSheep.BakuEngine.CameraModule
{
	[RequireComponent(typeof(CinemachineCamera))]
	public class PlayerTrackingCamera : MonoBehaviour
	{
		[Inject]
		private IPlayerCameraTargets _targets;

		private CinemachineCamera _camera;

		private void Awake()
		{
		}

		[Inject]
		private void Inject()
		{
			_camera = GetComponent<CinemachineCamera>();
			_camera.Follow = _targets.Main;
		}
	}
}