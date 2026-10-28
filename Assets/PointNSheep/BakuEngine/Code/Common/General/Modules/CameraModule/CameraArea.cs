using System;
using System.Linq;
using PointNSheep.BakuEngine.Interactables;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Splines;
using MathExtensions = PointNSheep.BakuEngine.Utils.MathExtensions;

namespace PointNSheep.BakuEngine.CameraModule
{
	public class CameraArea : ObjectTrigger<CameraTarget>
	{
		public enum PriorityMode
		{
			ByAreaMode,
			Manual
		}

		public enum Mode { Mix, Single }
		[FormerlySerializedAs("mode")]
		public Mode areaMode;
		[OnValueChanged(nameof(RefreshCamerasArray))]
		[ShowIf(nameof(areaMode), Mode.Single)]
		[SerializeField] private CinemachineCamera singleTarget;
		[OnValueChanged(nameof(RefreshCamerasArray))]
		[ShowIf(nameof(areaMode), Mode.Mix)]
		[SerializeField] private CinemachineCamera mixTargetA;
		[OnValueChanged(nameof(RefreshCamerasArray))]
		[ShowIf(nameof(areaMode), Mode.Mix)]
		[SerializeField] private CinemachineCamera mixTargetB;
		public PriorityMode priorityMode;
		[ShowIf(nameof(priorityMode), PriorityMode.Manual)]
		public int manualPriority;
		[ShowInInspector, ShowIf(nameof(priorityMode), PriorityMode.ByAreaMode)]
		public int AutoPriority => GetAreaModePriority();

		public CinemachineCamera MixTargetA => mixTargetA; 
		public CinemachineCamera MixTargetB => mixTargetB; 
		
		private PositionLerper _positionLerper;

		public int Priority
		{
			get
			{
				switch (priorityMode)
				{
					case PriorityMode.ByAreaMode:
						return GetAreaModePriority();
					case PriorityMode.Manual:
						return manualPriority;
					default:
						throw new ArgumentOutOfRangeException();
				}
			}
		}

		private int GetAreaModePriority()
		{
			switch (areaMode)
			{
				case Mode.Mix:
					return 1;
				case Mode.Single:
					return 0;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		private CameraTransitionMixer _mixer;
		
		public CinemachineCamera[] Cams { get; private set; }
		public float[] Weights { get; private set; }
		public CameraTarget Target { get; private set; }

		public void RefreshWeights()
		{
			if (Target == null)
				return;
			
			switch (areaMode)
			{
				case Mode.Mix:
					RefreshMix();
					break;
				case Mode.Single:
					Weights[0] = 1;
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}

		private void RefreshMix()
		{
			if (_positionLerper != null)
			{
				Weights[1] = _positionLerper.GetLerp(Target.transform.position);
				Weights[0] = 1 - Weights[1];
			}
			else
			{
				Weights[1] = MathExtensions.GetInverseLerpProjection(Cams[0].State.GetCorrectedPosition(), Cams[1].State.GetCorrectedPosition(), Target.transform.position);
				Weights[0] = 1 - Weights[1];
			}
		}

		#region Initialization
		protected override void OnAwake()
		{
			_mixer = GetComponentInParent<CameraTransitionMixer>();
			_positionLerper = GetComponent<PositionLerper>(); 
			RefreshCamerasArray();
		}		
		private void RefreshCamerasArray()
		{
			Cams = areaMode switch
			{
				Mode.Mix => new[] { mixTargetA, mixTargetB },
				Mode.Single => new[] { singleTarget },
				_ => throw new ArgumentOutOfRangeException()
			};
			Weights = new float[Cams.Length];
		}
		#endregion

		#region Object Trigger Implementation
		protected override void OnTriggered(CameraTarget target)
		{
			Debug.Assert(Target == null);
			Target = target;
			_mixer.AreaActive(this);
		}
		protected override void OnExit(CameraTarget target)
		{
			Debug.Assert(Target == target);
			Target = null;
			_mixer.AreaInactive(this);
		}
		#endregion


		private void OnDrawGizmosSelected()
		{
			if (areaMode == Mode.Mix && mixTargetA != null && mixTargetB != null)
			{
				Gizmos.color = Color.red;
				Gizmos.DrawLine(mixTargetA.transform.position, mixTargetB.transform.position);
			}
		}

		[Button]
		private void AutoFind()
		{
			RuntimeEditorUtils.SafeSaveUndo(this, "Find Cameras");
			var inOrder = transform.parent.GetComponentsInChildren<CinemachineCamera>().OrderBy(c=>Vector2.Distance(transform.position, c.State.GetCorrectedPosition())).ToArray();

			switch (areaMode)
			{
				case Mode.Mix:
					mixTargetA = inOrder[0];
					mixTargetB = inOrder[1];
					break;
				case Mode.Single:
					singleTarget = inOrder[0];
					break;
				default:
					throw new ArgumentOutOfRangeException();
			}
		}
	}
}