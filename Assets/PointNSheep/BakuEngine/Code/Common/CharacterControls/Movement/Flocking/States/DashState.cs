using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.AI;

namespace PointNSheep.BakuEngine.CharacterControls
{

    public partial class FlockingSeeker2D
    {

        private class DashState : FlockingSeeker2D.State
        {
            private Vector3 direction;
            private float distance;
            private float speed;
            private AnimationCurve speedCurve;
            private ObstacleAvoidanceType avoidance;
            private float acel;
            private float duration;
            private Action callback;
            private bool isBackwards;
            private Timer timeInState;

            public DashState(Vector3 direction, float distance, float speed, AnimationCurve positionCurve, Action callback, bool isBackwards)
            {
                this.direction = direction;
                this.distance = distance;
                this.speed = speed;
                this.speedCurve = positionCurve?.Derivative(200, .2f);
                duration = distance / speed;
                this.callback = callback;
                this.isBackwards = isBackwards;
                // Debug.Log($"<color='red'>Started Dash dir: {direction}, dist: {distance}, speed: {speed}</color>");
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
                Context.LookDirection = isBackwards ? -direction : direction;
            }
            public override void Update()
            {
                float t = timeInState.ElapsedSeconds / duration;
                Context._navMeshAgent.velocity = Vector2.zero;
                float delta = GetDelta(t);
                Context._navMeshAgent.Move(direction * delta);
                // Context._navMeshAgent.velocity = direction * speed;
                // Debug.Log($"Vel{Context._navMeshAgent.velocity}");

                if(timeInState.ElapsedSeconds > duration)
                {
                    if (Context.Target == null)
                        ExitTo(new NoTargetState());
                    else
                        ResetToFollow();
                }
            }

            private float GetDelta(float t)
            {
                if(speedCurve == null)
                    return speed * Time.deltaTime;
                else
                {
                    float alpha = speedCurve.Evaluate(t);
                    // Debug.Log($"DashAlpha{alpha}");
                    return alpha * speed * Time.deltaTime;
                }

            }

            protected override void End()
            {
                Context._navMeshAgent.velocity = Vector2.zero;
                Context._navMeshAgent.obstacleAvoidanceType = avoidance;
                Context._navMeshAgent.acceleration = acel;
                callback?.Invoke();
            }
        }
    }
}