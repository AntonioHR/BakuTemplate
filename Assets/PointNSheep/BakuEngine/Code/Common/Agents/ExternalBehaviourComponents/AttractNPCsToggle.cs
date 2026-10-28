using System;
using System.Collections.Generic;
using CleverCrow.Fluid.BTs.Trees;
using PointNSheep.BakuEngine.CharacterControls;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.Agents.ExternalBehaviourComponents {
    public class AttractNpcsToggle : BakuToggleBase {
        public bool triggerAgentReset = true;
        public int priority;
        public List<FluidBtAgent> agents;
        public Transform targetPositionOverride;

        public bool moveDirectlyToPoint;
        private Transform Target => targetPositionOverride ?? transform;


        private void Awake() {
            foreach (var agent in agents) {
                agent.AddSubtree(BuildSubtree(agent), priority);
            }
        }
        protected override void Refresh(bool value) {
            if (triggerAgentReset && value) {
                foreach (var agent in agents) {
                    agent.Reset();
                }
            }
        }
        private BehaviorTreeBuilder BuildSubtree(FluidBtAgent agent) {
            var seeker = agent.GetComponent<FlockingSeeker2D>();
            return new BehaviorTreeBuilder(agent.gameObject)
                .Sequence()
                    .Condition(Check)
                    .MoveToTarget(seeker, Target, approachMode:moveDirectlyToPoint)
                .End();
        }
        private bool Check() {
            return this.State == true;
        }
        

        private void OnDrawGizmos()
        {
            foreach (var a in agents) {
                Gizmos.color = Color.yellowNice;
				
                Gizmos.DrawLine(a.transform.position,  Target.position);
            }
        }
    }
}
