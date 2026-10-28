using System;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;
using UnityEngine.AI;

namespace PointNSheep.BakuEngine.CharacterControls
{

    public partial class FlockingSeeker2D
    {

        private class IntoCollisionDashState : FlockingSeeker2D.State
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
            private bool wasRegularExit;

            private float collisionsCheckThreshold = .5f;
            private bool collisionsEnabled;

            public IntoCollisionDashState(Vector3 direction, float distance, float speed, AnimationCurve positionCurve, Action callback, bool isBackwards)
            {
                this.direction = direction;
                this.distance = distance;
                this.speed = speed;
                this.speedCurve = positionCurve?.Derivative(200, .2f);
                duration = distance / speed;
                this.callback = callback;
                this.isBackwards = isBackwards;
                Debug.Log($"<color='red'>Started Dash dir: {direction}, dist: {distance}, speed: {speed}</color>");
            }
            protected override void Begin()
            {
                timeInState = Timer.CreateAndStart();
                Context.LookDirection = isBackwards ? -direction : direction;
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
                if (!collisionsEnabled)
                {
                    Context.transform.position += direction * delta;

                    if (t > collisionsCheckThreshold)
                        TryEnableCollisions();
                }
                else
                {
                    Context._navMeshAgent.Move(direction * delta);
                }


                if (timeInState.ElapsedSeconds > duration)
                {
                    PerformRegularExit();
                }
            }

            private void TryEnableCollisions()
            {
                if(NavMesh.SamplePosition(Context.transform.position, out NavMeshHit hit, .1f, NavMesh.AllAreas))
                {
                    EnableCollisions();
                }
            }

            private void EnableCollisions()
            {
                collisionsEnabled = true;
                Context._navMeshAgent.enabled = true;
                Context._navMeshAgent.Warp(Context.transform.position);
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
                Context._navMeshAgent.velocity = Vector2.zero;
                EnableCollisions();
                if (!wasRegularExit)
                    FireCallback();
            }


            private void FireCallback()
            {
                callback?.Invoke();
            }
            public override void DashRequest(Vector3 direction, float distance, float speed, AnimationCurve positionCurve, Action callback, bool isBackwards)
            {
                ExitTo(new DashState(direction, distance, speed, positionCurve, callback, isBackwards));
            }
        }
    }
}