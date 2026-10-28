using System;
using System.Collections.Generic;
using System.Linq;
using CleverCrow.Fluid.BTs.Tasks;
using CleverCrow.Fluid.BTs.Trees;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Utils;
using TriInspector;
using UnityEngine;
using UnityEngine.Splines;

namespace PointNSheep.BakuEngine.Agents
{
	[RequireComponent(typeof(FlockingSeeker2D))]
	public class StayInPlaceBehaviourComponent : FluidBTBehaviourComponent
	{
		[SerializeField] private float waitTime = 1;
		private FlockingSeeker2D _seeker;
		protected override void Init()
		{
			_seeker = GetComponent<FlockingSeeker2D>();
		}
		
		protected override BehaviorTreeBuilder GenerateSubTree() {
			return _seeker.StandStillTree(waitTime);
		}
	}


}