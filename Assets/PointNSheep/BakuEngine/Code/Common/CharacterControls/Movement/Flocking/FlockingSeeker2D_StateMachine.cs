using System;
using PointNSheep.BakuEngine.StateMachines;
using PointNSheep.BakuEngine.Utils;
using UnityEngine;

namespace PointNSheep.BakuEngine.CharacterControls
{
    [RequireComponent(typeof(Rigidbody2D))]
    public partial class FlockingSeeker2D 
    {

        public class StateMachine : StateMachine<FlockingSeeker2D, FlockingSeeker2D.State>
        {
            public override State GetDefaultState(FlockingSeeker2D context) => new FlockingSeeker2D.NoTargetState();

            public string StateName => CurrentState?.GetType().Name;
        }
        public abstract class State : State<FlockingSeeker2D, FlockingSeeker2D.State>
        {
            public virtual Vector2 Velocity => Context._navMeshAgent.velocity;

            public virtual void OnTargetChanged() { }

            public virtual void FixedUpdate() { }
            public virtual void Update() { }
            public virtual void DashRequest(Vector3 direction, float distance, float speed, AnimationCurve positionCurve, Action callback, bool isBackwards) 
            {
                if(Context._navMeshAgent.enabled)
                    ExitTo(new FlockingSeeker2D.DashState(direction, distance, speed, positionCurve, callback, isBackwards));
                else
                    ExitTo(new FlockingSeeker2D.IntoCollisionDashState(direction, distance, speed, positionCurve, callback, isBackwards));

            }


            public void ResetToFollow()
            {
                ExitTo(Context.ActiveMovementStyle.GenerateState());
            }

            public virtual void StopRequested(float seconds, Vector3 lookDireciton, Action callback)
            {
                ExitTo(new FlockingSeeker2D.StoppedWaitState(lookDireciton, seconds, callback));
            }

            protected Vector2 GetPullAway()
            {
                if (!Context.keepDistanceEnabled && !Context._approachModeOn)
                    return Vector2.zero;
                
                Vector2 result = Vector2.zero;
                float minDistance = Context._approachModeOn? Context._navMeshAgent.stoppingDistance : Context.minDistance;
                float currDistance = Context.FromTarget.magnitude;
                if( currDistance < minDistance)
                {

                    float moveAwaySpeed = Vector2.Dot(Context._navMeshAgent.velocity , Context.FromTarget.normalized);
                    if(moveAwaySpeed < Context.pushAwaySpeedCap)
                    {
                        float pen = (minDistance - currDistance) / Context.maxPushPenetration;
                        float forceScale = pen * (1- Context.minForceScale) + Context.minForceScale;
                        Vector2 direction = !Context.IsInUndesiredArea()? Context.FromTarget.normalized : GetBestEscapeDirection();
                        result += Context.FromTarget.normalized * (Context.pushFromTarget * Time.deltaTime * forceScale);
                    }
                }
                return result;
            }

            private Vector2 GetBestEscapeDirection()
            {
                Vector2 toDestination = (Context._navMeshAgent.destination - (Vector2) Context.transform.position);

                var toPursuer = Context.FromTarget.normalized;
                Vector2[] options = { -toPursuer, -toPursuer.Rot90(), -toPursuer.Rot90(clockwise: false) };


                return options.WithMaxValue(o => Vector2.Dot(o, toDestination));
            }

            public void RefreshFollowState()
            {
                if(!Context.stopRequests.HasAny)
                    ExitTo(Context.ActiveMovementStyle.GenerateState());
                else
                    ExitTo(new StoppedState());
            }

            public virtual void DoDialogueMoveTo(Vector3 target, float? speed, bool flip, Action<bool> callback)
            {
                 var dir = target - Context.transform.position;
                ExitTo(new FlockingSeeker2D.NonCollisionDashState(dir.normalized, dir.magnitude, speed?? Context._navMeshAgent.speed, flip, null, ()=>callback?.Invoke(true)));
            }

            public virtual void MovementStyleChanged()
            {
            }

            public virtual void OnDrawGizmos()
            {
            }
        }
    }
}
