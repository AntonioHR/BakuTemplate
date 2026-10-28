using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.AI;

namespace PointNSheep.BakuEngine.CharacterControls
{

    public partial class FlockingSeeker2D
    {

        private class StoppedWaitState : FlockingSeeker2D.State
        {
            private Vector3 direction;
            private float duration;
            private Action callback;
            private ObstacleAvoidanceType avoidance;
            private float acel;
            private Timer timeInState;

            public StoppedWaitState(Vector3 lookDirection, float duration, Action callback)
            {
                this.direction = lookDirection;
                this.duration = duration;
                this.callback = callback;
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

                timeInState = Timer.CreateAndStart();
                Context.LookDirection = direction;
            }
            public override void Update()
            {
                float t = timeInState.ElapsedSeconds / duration;
                Context._navMeshAgent.velocity = Vector2.zero;

                if(timeInState.ElapsedSeconds > duration)
                {
                    if (Context.Target == null)
                        ExitTo(new NoTargetState());
                    else
                        ResetToFollow();
                }
            }

            protected override void End()
            {
                Context._navMeshAgent.velocity = Vector2.zero;
                Context._navMeshAgent.obstacleAvoidanceType = avoidance;
                Context._navMeshAgent.acceleration = acel;
                callback?.Invoke();
            }
            public override void StopRequested(float seconds, Vector3 lookDireciton, Action callback)
            {
                this.callback?.Invoke();
                this.callback = callback;
                this.direction = lookDireciton;
                Context.LookDirection = direction;
                this.duration += seconds;

            }
        }
    }
}