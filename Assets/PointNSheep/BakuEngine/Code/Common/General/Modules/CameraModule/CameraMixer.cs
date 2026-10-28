using PointNSheep.BakuEngine.Utils;
using Unity.Cinemachine;
using UnityEngine;

namespace PointNSheep.BakuEngine.CameraModule
{
	public class CameraMixer
	{
		private readonly float _seekSpeedBase;
		private readonly float _seekSpeedMax;
		private readonly float[] _values;
		private readonly float[] _targetWeights;
		private readonly CinemachineMixingCamera _mixCam;
		private Timer _transitionTimer = Timer.CreateWithInfiniteElapsed();
		private readonly float _countdownTime;

		public CameraMixer(CinemachineMixingCamera mixCam, float seekSpeed, float seekSpeedMultiplier, float countdownTime)
		{
			_mixCam = mixCam;
			_seekSpeedBase = seekSpeed;
			_seekSpeedMax = seekSpeed * seekSpeedMultiplier;
			_countdownTime = countdownTime;
			_values = new float[_mixCam.ChildCameras.Count];
			_targetWeights = new float[_mixCam.ChildCameras.Count];
		}

		public void OnTransition()
		{
			_transitionTimer.StartCountdown(_countdownTime);
		}
		public void LockToCurrentMax()
		{
			int maxIndex = 0;
			for (int i = 1; i < _values.Length; i++)
			{
				if (_values[i] > _values[maxIndex])
				{
					maxIndex = i;
				}
			}
			SetTargetTo(maxIndex, 1);
		}
		
		public void SetTargetsTo(int[] indices, float[] values)
		{
			Debug.Assert(indices.Length == values.Length);
			
			for (int i = 0; i < _targetWeights.Length; i++)
			{
				_targetWeights[i] = 0;
			}

			for (int i = 0; i < indices.Length; i++)
			{
				_targetWeights[indices[i]] = values[i];
			}
		}
		
		public void SetTargetTo(int index, float value)
		{
			for (int i = 0; i < _targetWeights.Length; i++)
			{
				_targetWeights[i] = 0;
			}

			_targetWeights[index] = value;
		}

		public void Update(float deltaTime)
		{
			float seek = Mathf.Lerp(_seekSpeedBase, _seekSpeedMax, _transitionTimer.CountdownAlpha ?? 1);
			for (int i = 0; i < _values.Length; i++)
			{
				_values[i] = Mathf.MoveTowards(_values[i], _targetWeights[i], seek * deltaTime);
				_mixCam.SetWeight(i, _values[i]);
			}
		}

		public void LockToClosestTo(CameraTarget target)
		{
			var closest = _mixCam.ChildCameras.WithMinValue(c =>
				Vector2.Distance(c.transform.position, target.transform.position));
			int index = _mixCam.ChildCameras.IndexOf(closest);
			SetTargetTo(index, 1);
		}
	}
}