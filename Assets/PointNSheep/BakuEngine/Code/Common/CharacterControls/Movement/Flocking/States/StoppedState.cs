using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.AI;

namespace PointNSheep.BakuEngine.CharacterControls
{

    public partial class FlockingSeeker2D
    {
        private class StoppedState : FlockingSeeker2D.State
        {
            private ObstacleAvoidanceType avoidance;
            private float acel;

            public StoppedState()
            {
            }
            protected override void Begin()
            {
                Context._navMeshAgent.isStopped = true;
                // Context._navMeshAgent.velocity = direction * speed;
                Context._navMeshAgent.velocity = Vector2.zero;
                avoidance = Context._navMeshAgent.obstacleAvoidanceType;
                acel = Context._navMeshAgent.acceleration;
                
                Context._navMeshAgent.obstacleAvoidanceType = UnityEngine.AI.ObstacleAvoidanceType.NoObstacleAvoidance;
                Context._navMeshAgent.acceleration = 0;
            }
            public override void Update()
            {
                Context._navMeshAgent.velocity = Vector2.zero;
            }

            protected override void End()
            {
                Context._navMeshAgent.velocity = Vector2.zero;
                Context._navMeshAgent.obstacleAvoidanceType = avoidance;
                Context._navMeshAgent.acceleration = acel;
            }
        }
    }
}