using System;
using System.Collections.Generic;
using System.Linq;
using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Trees;
using Plugins.Navigation2D;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Splines;

namespace PointNSheep.BakuEngine.Agents
{
	[RequireComponent(typeof(FlockingSeeker2D))]
	public class SplineStraightLinePatrolAgent : FluidBTBehaviourComponent
	{
		[SerializeField] private SplinePathMode mode = SplinePathMode.Loop;
		[SerializeField] private SplineContainer splineContainer;
		[Dropdown(nameof(_GetSplineIndices))]
		[SerializeField] private int splineIndex;
		[SerializeField] private float waitTimeRegular = 1;
		[ShowIf(nameof(mode), SplinePathMode.PingPong)]
		[SerializeField] private float waitTimeRegularExtremities = 1;
		
		[ShowInInspector, ReadOnly]
		private readonly SplineMovementPreset _preset = new SplineMovementPreset();
		
		private FlockingSeeker2D _seeker;
		private Spline _spline;
		private bool _splineDirty = true;

		protected override void Init()
		{
			_seeker = GetComponent<FlockingSeeker2D>();
			RefreshPreset();
		}

		private void OnValidate()
		{
			RefreshPreset();
		}

		private void RefreshPreset()
		{
			_splineDirty = _preset.splineIndex != splineIndex || _preset.splineContainer != splineContainer;
			_preset.mode = mode;
			_preset.splineContainer = splineContainer;
			_preset.splineIndex = splineIndex;
			_preset.waitTimeRegular = waitTimeRegular;
			_preset.waitTimeRegularExtremities = waitTimeRegularExtremities;
		}


		protected override BehaviorTreeBuilder GenerateSubTree()
		{
			return _preset.Build(_seeker).BuildSplineMovementTree();
		}

		private void RefreshSpline()
		{
			if (_splineDirty)
			{
				_spline = _preset.GetSpline();
			}
		}

		private void OnDrawGizmosSelected()
		{
			RefreshSpline();
			_preset.DrawGizmos(_spline);
		}

		#region Inspector Utilities
		private int[] _GetSplineIndices()
		{
			return Enumerable.Range(0, splineContainer.Splines.Count).ToArray();
		}
		#endregion
	}
}