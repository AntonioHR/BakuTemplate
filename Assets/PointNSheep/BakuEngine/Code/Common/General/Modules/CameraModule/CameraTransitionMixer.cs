using System;
using System.Collections.Generic;
using System.Linq;
using PointNSheep.BakuEngine.Utils;
using Unity.Cinemachine;
using UnityEngine;

namespace PointNSheep.BakuEngine.CameraModule
{
	[RequireComponent(typeof(CinemachineMixingCamera))]
	public class CameraTransitionMixer : MonoBehaviour
	{
		public float seekSpeed = .25f;
		public float seekSpeedMultiplier = 4;
		public float countdownTime = .75f;
		private readonly List<CameraArea> _activeAreas = new List<CameraArea>();
		private CinemachineMixingCamera _mixCam;
		private float[] _targetWeights;
		private Dictionary<CinemachineVirtualCameraBase, int> _indices;
		private CameraMixer _mixer;
		
		private bool foundTargetArea = false;
		private CameraTarget _target;

		public CameraArea TargetArea { get; private set; }
		private void Awake()
		{
			_target = FindAnyObjectByType<CameraTarget>(FindObjectsInactive.Include);
			_mixCam = GetComponent<CinemachineMixingCamera>();
			var childCams = _mixCam.ChildCameras;
			_indices = childCams.ToDictionary(c=>c, childCams.IndexOf);
			_mixer = new CameraMixer(_mixCam, seekSpeed, seekSpeedMultiplier, countdownTime);
			
		}

		public void AreaActive(CameraArea cameraArea)
		{
			_activeAreas.Add(cameraArea);
			RecalculateTargetArea();
		}

		public void AreaInactive(CameraArea cameraArea)
		{
			_activeAreas.Remove(cameraArea);
			RecalculateTargetArea();
		}

		private void FixedUpdate()
		{
			PerformUpdate(Time.fixedDeltaTime);
		}

		private void PerformUpdate(float? deltaTimeOverride = null)
		{
			if (TargetArea != null)
			{
				TargetArea.RefreshWeights();
				var indices = TargetArea.Cams.Select(c=>_indices[c]).ToArray();
				_mixer.SetTargetsTo(indices, TargetArea.Weights);
				foundTargetArea = true;
			}

			if (!foundTargetArea)
			{
				_mixer.LockToClosestTo(_target);
			}
			
			_mixer.Update(deltaTimeOverride ?? Time.deltaTime);
		}

		private void RecalculateTargetArea()
		{
			var prev = TargetArea;
			TargetArea = _activeAreas.OrderByDescending(a => a.Priority).FirstOrDefault();
			if (prev != TargetArea)
			{
				_mixer.OnTransition();
					
				if (TargetArea == null)
				{
					_mixer.LockToCurrentMax();
				}
			}
		}

	}
}