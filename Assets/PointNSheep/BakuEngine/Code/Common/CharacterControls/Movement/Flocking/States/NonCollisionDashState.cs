using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.AI;

namespace PointNSheep.BakuEngine.CharacterControls
{

    public partial class FlockingSeeker2D
    {

        private class NonCollisionDashState : FlockingSeeker2D.State
        {
            private Vector3 direction;
            private float distance;
            private float speed;
            private bool flip;
            private AnimationCurve speedCurve;
            private ObstacleAvoidanceType avoidance;
            private float acel;
            private float duration;
            private Action callback;
            private Timer timeInState;
            private bool wasRegularExit;

            public override Vector2 Velocity => direction * speed;

            public NonCollisionDashState(Vector3 direction, float distance, float speed, bool flip, AnimationCurve positionCurve, Action callback)
            {
                this.direction = direction;
                this.distance = distance;
                this.speed = speed;
                this.flip = flip;
                this.speedCurve = positionCurve?.Derivative(200, .2f);
                duration = distance / speed;
                this.callback = callback;
                Debug.Log($"<color='red'>Started Dash dir: {direction}, dist: {distance}, speed: {speed}</color>");
            }
            protected override void Begin()
            {
                if(Context._navMeshAgent.isOnNavMesh)
                    Context._navMeshAgent.isStopped = true;
                Context._navMeshAgent.enabled = false;

                timeInState = Timer.CreateAndStart();
                Context.LookDirection = flip ? direction.WithX(-direction.x) : direction;
            }
            public override void Update()
            {
                if(duration == 0)
                {
                    PerformRegularExit();
                    return;
                }
                float t = timeInState.ElapsedSeconds / duration;
                float delta = GetDelta(t);
                Context.transform.position += direction * delta;

                if(timeInState.ElapsedSeconds > duration)
                {
                    PerformRegularExit();
                }
            }

            private void PerformRegularExit()
            {
                wasRegularExit = true;
                if (Context.Target == null)
                    ExitTo(new NoTargetState());
                else
                    ResetToFollow();

                FireCallback();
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
                var pos = Context.transform.position;
                Context._navMeshAgent.velocity = Vector2.zero;
                Context._navMeshAgent.enabled = true;
                Context._navMeshAgent.Warp(pos);
                if(!wasRegularExit)
                    FireCallback();
            }

            private void FireCallback()
            {
                callback?.Invoke();
            }
        }
    }
}